using EmlakCrm.Data;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmlakCrm.Web.Controllers;

// Office details shown on screens and printed documents.
public class SettingsController : Controller
{
    private readonly AppDbContext _db;
    private readonly CurrentOffice _currentOffice;
    private readonly FileStorage _storage;

    public SettingsController(AppDbContext db, CurrentOffice currentOffice, FileStorage storage)
    {
        _db = db;
        _currentOffice = currentOffice;
        _storage = storage;
    }

    public async Task<IActionResult> Index()
    {
        var o = await _currentOffice.GetAsync();
        ViewBag.HasLogo = System.IO.File.Exists(_storage.LogoPath);
        return View(new OfficeSettingsViewModel
        {
            Name = o.Name,
            Phone = o.Phone,
            Email = o.Email,
            Address = o.Address,
            AuthorizationNumber = o.AuthorizationNumber,
            DefaultSaleCommissionRate = o.DefaultSaleCommissionRate,
            DefaultRentCommissionRate = o.DefaultRentCommissionRate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(FileStorage.MaxImageBytes + 1_000_000)]
    public async Task<IActionResult> Index(OfficeSettingsViewModel form)
    {
        if (form.Logo is { Length: > 0 } logo)
        {
            if (logo.Length > FileStorage.MaxImageBytes)
                ModelState.AddModelError(nameof(form.Logo), "Logo en fazla 15 MB olabilir.");
            else if (await FileStorage.DetectImageAsync(logo) is null)
                ModelState.AddModelError(nameof(form.Logo), "Logo JPG, PNG veya WEBP olmalı.");
        }
        if (!ModelState.IsValid)
        {
            ViewBag.HasLogo = System.IO.File.Exists(_storage.LogoPath);
            return View(form);
        }

        var o = await _currentOffice.GetAsync();
        o.Name = form.Name.Trim();
        o.Phone = form.Phone?.Trim();
        o.Email = form.Email?.Trim();
        o.Address = form.Address?.Trim();
        o.AuthorizationNumber = form.AuthorizationNumber?.Trim();
        o.DefaultSaleCommissionRate = form.DefaultSaleCommissionRate;
        o.DefaultRentCommissionRate = form.DefaultRentCommissionRate;
        o.UpdatedAt = DateTime.UtcNow;

        if (form.Logo is { Length: > 0 })
        {
            await FileStorage.SaveAsync(form.Logo, _storage.LogoPath);
            System.IO.File.WriteAllText(_storage.LogoPath + ".type", (await FileStorage.DetectImageAsync(form.Logo))!.Value.ContentType);
        }

        await _db.SaveChangesAsync();
        TempData["Message"] = "Ayarlar kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveLogo()
    {
        FileStorage.TryDelete(_storage.LogoPath);
        FileStorage.TryDelete(_storage.LogoPath + ".type");
        TempData["Message"] = "Logo kaldırıldı, varsayılan logo kullanılacak.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Settings/Logo — the uploaded logo, or the built-in one.
    [ResponseCache(Duration = 60)]
    public IActionResult Logo()
    {
        if (System.IO.File.Exists(_storage.LogoPath))
        {
            var type = System.IO.File.Exists(_storage.LogoPath + ".type")
                ? System.IO.File.ReadAllText(_storage.LogoPath + ".type")
                : "image/jpeg";
            return PhysicalFile(_storage.LogoPath, type);
        }
        return Redirect("~/img/logo.jpg");
    }
}
