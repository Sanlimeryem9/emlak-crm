using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

public class PropertiesController : Controller
{
    private const string DefaultCity = "Kahramanmaraş";
    private readonly AppDbContext _db;

    public PropertiesController(AppDbContext db) => _db = db;

    // GET /Properties
    public async Task<IActionResult> Index()
    {
        var properties = await _db.Properties
            .Include(p => p.Neighborhood).ThenInclude(n => n.District)
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return View(properties);
    }

    // GET /Properties/Create
    public async Task<IActionResult> Create()
    {
        await FillDistrictsAsync();
        return View(new PropertyFormViewModel());
    }

    // POST /Properties/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PropertyFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await FillDistrictsAsync();
            return View(form);
        }

        var officeId = await OfficeSeeder.EnsureDefaultOfficeAsync(_db);

        // Reuse the owner if this phone number is already registered.
        var owner = await _db.People.FirstOrDefaultAsync(p => p.OfficeId == officeId && p.Phone == form.OwnerPhone)
                    ?? new Person { OfficeId = officeId, FullName = form.OwnerName, Phone = form.OwnerPhone };

        var property = new Property
        {
            OfficeId = officeId,
            Title = form.Title,
            Type = form.Type,
            ListingType = form.ListingType,
            ListPrice = form.ListPrice,
            AreaM2 = form.AreaM2,
            NeighborhoodId = form.NeighborhoodId,
            Address = form.Address,
            Description = form.Description,
            Owner = owner
        };

        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Mülk kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillDistrictsAsync()
    {
        var districts = await _db.Districts
            .Where(d => d.City.Name == DefaultCity)
            .OrderBy(d => d.Name)
            .ToListAsync();
        ViewBag.Districts = new SelectList(districts, "Id", "Name");
    }
}
