using EmlakCrm.Data;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

// Property photos: upload, show, choose cover, delete.
public class PhotosController : Controller
{
    private const int MaxFilesPerUpload = 30;
    private readonly AppDbContext _db;
    private readonly FileStorage _storage;

    public PhotosController(AppDbContext db, FileStorage storage)
    {
        _db = db;
        _storage = storage;
    }

    // POST /Photos/Upload — several files at once
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxFilesPerUpload * FileStorage.MaxImageBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxFilesPerUpload * FileStorage.MaxImageBytes)]
    public async Task<IActionResult> Upload(int propertyId, List<IFormFile> files)
    {
        var property = await _db.Properties.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == propertyId);
        if (property is null) return NotFound();

        if (files.Count == 0)
        {
            TempData["Error"] = "Fotoğraf seçilmedi.";
            return RedirectToProperty(propertyId);
        }

        var skipped = new List<string>();
        var nextOrder = property.Photos.Count == 0 ? 0 : property.Photos.Max(p => p.SortOrder) + 1;
        var added = 0;

        foreach (var file in files.Take(MaxFilesPerUpload))
        {
            var kind = file.Length is > 0 and <= FileStorage.MaxImageBytes ? await FileStorage.DetectImageAsync(file) : null;
            if (kind is null)
            {
                skipped.Add(file.FileName);
                continue;
            }

            var name = Guid.NewGuid().ToString("N") + kind.Value.Ext;
            await FileStorage.SaveAsync(file, Path.Combine(_storage.PropertyFolder(propertyId), name));
            property.Photos.Add(new PropertyPhoto
            {
                FileName = name,
                ContentType = kind.Value.ContentType,
                SizeBytes = file.Length,
                SortOrder = nextOrder++,
                IsCover = false
            });
            added++;
        }

        // The first photo ever uploaded becomes the cover.
        if (added > 0 && !property.Photos.Any(p => p.IsCover))
            property.Photos.OrderBy(p => p.SortOrder).First().IsCover = true;

        await _db.SaveChangesAsync();

        if (added > 0) TempData["Message"] = $"{added} fotoğraf yüklendi.";
        if (skipped.Count > 0)
            TempData["Error"] = $"{skipped.Count} dosya yüklenmedi (JPG, PNG veya WEBP olmalı, en fazla 15 MB): {string.Join(", ", skipped.Take(5))}";
        return RedirectToProperty(propertyId);
    }

    // GET /Photos/File/5
    [ResponseCache(Duration = 86400)]
    public async Task<IActionResult> File(int id)
    {
        var photo = await _db.PropertyPhotos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (photo is null) return NotFound();

        var path = Path.Combine(_storage.PropertyFolder(photo.PropertyId), photo.FileName);
        return System.IO.File.Exists(path) ? PhysicalFile(path, photo.ContentType) : NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetCover(int id)
    {
        var photo = await _db.PropertyPhotos.FindAsync(id);
        if (photo is null) return NotFound();

        var siblings = await _db.PropertyPhotos.Where(p => p.PropertyId == photo.PropertyId).ToListAsync();
        foreach (var p in siblings) p.IsCover = p.Id == id;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Kapak fotoğrafı değiştirildi.";
        return RedirectToProperty(photo.PropertyId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = await _db.PropertyPhotos.FindAsync(id);
        if (photo is null) return NotFound();

        var propertyId = photo.PropertyId;
        _db.PropertyPhotos.Remove(photo);

        if (photo.IsCover)
        {
            var next = await _db.PropertyPhotos
                .Where(p => p.PropertyId == propertyId && p.Id != id)
                .OrderBy(p => p.SortOrder)
                .FirstOrDefaultAsync();
            if (next is not null) next.IsCover = true;
        }
        await _db.SaveChangesAsync();
        FileStorage.TryDelete(Path.Combine(_storage.PropertyFolder(propertyId), photo.FileName));

        TempData["Message"] = "Fotoğraf silindi.";
        return RedirectToProperty(propertyId);
    }

    private IActionResult RedirectToProperty(int id) =>
        RedirectToAction("Details", "Properties", new { id }, "photos");
}
