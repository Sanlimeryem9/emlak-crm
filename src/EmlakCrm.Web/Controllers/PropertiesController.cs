using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;
using EmlakCrm.Services;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

public class PropertiesController : Controller
{
    private const string DefaultCity = "Kahramanmaraş";
    private readonly AppDbContext _db;
    private readonly MatchingService _matching;

    public PropertiesController(AppDbContext db, MatchingService matching)
    {
        _db = db;
        _matching = matching;
    }

    // GET /Properties?q=&type=&listing=&status=&damage=
    public async Task<IActionResult> Index(PropertyFilter filter)
    {
        var query = _db.Properties
            .Include(p => p.Neighborhood).ThenInclude(n => n.District)
            .Include(p => p.Owner)
            .Include(p => p.Building)
            .Include(p => p.ApartmentDetail)
            .Include(p => p.Photos.Where(ph => ph.IsCover))
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var q = filter.Q.Trim().ToLower();
            query = query.Where(p => p.Title.ToLower().Contains(q)
                                  || p.Address.ToLower().Contains(q)
                                  || p.Neighborhood.Name.ToLower().Contains(q)
                                  || p.Owner.FullName.ToLower().Contains(q)
                                  || p.Owner.Phone.Contains(q));
        }
        if (filter.Type is { } type) query = query.Where(p => p.Type == type);
        if (filter.Listing is { } listing) query = query.Where(p => p.ListingType == listing);
        if (filter.Status is { } status) query = query.Where(p => p.Status == status);
        if (filter.Damage is { } damage) query = query.Where(p => p.Building != null && p.Building.DamageStatus == damage);
        if (filter.SafeOnly) query = query.Where(p => p.Building == null
                                                   || p.Building.DamageStatus == DamageStatus.None
                                                   || p.Building.DamageStatus == DamageStatus.Light);

        ViewBag.Filter = filter;
        return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync());
    }

    // GET /Properties/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var property = await LoadFullAsync(id);
        if (property is null) return NotFound();

        // Other listings in the same building share its damage info.
        ViewBag.SameBuilding = property.BuildingId is null
            ? new List<Property>()
            : await _db.Properties
                .Where(p => p.BuildingId == property.BuildingId && p.Id != id)
                .OrderBy(p => p.Title)
                .ToListAsync();

        ViewBag.Requests = await _matching.FindRequestsAsync(property);
        ViewBag.Appointments = await _db.Appointments
            .Include(a => a.Person)
            .Where(a => a.PropertyId == id)
            .OrderByDescending(a => a.StartsAt)
            .ToListAsync();
        return View(property);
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
        var property = new Property
        {
            OfficeId = officeId,
            Title = form.Title,
            Address = form.Address
        };
        await ApplyFormAsync(property, form, officeId);

        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Mülk kaydedildi.";
        return RedirectToAction(nameof(Details), new { id = property.Id });
    }

    // GET /Properties/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var property = await LoadFullAsync(id);
        if (property is null) return NotFound();

        await FillDistrictsAsync();
        return View("Create", PropertyFormViewModel.FromEntity(property));
    }

    // POST /Properties/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PropertyFormViewModel form)
    {
        var property = await LoadFullAsync(id);
        if (property is null) return NotFound();

        if (!ModelState.IsValid)
        {
            await FillDistrictsAsync();
            return View("Create", form);
        }

        await ApplyFormAsync(property, form, property.OfficeId);
        property.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Değişiklikler kaydedildi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Properties/SetStatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, PropertyStatus status)
    {
        var property = await _db.Properties.FindAsync(id);
        if (property is null) return NotFound();

        property.Status = status;
        property.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Durum güncellendi: {DisplayNames.Of(status)}";
        return RedirectToAction(nameof(Details), new { id });
    }

    private Task<Property?> LoadFullAsync(int id) => _db.Properties
        .Include(p => p.Neighborhood).ThenInclude(n => n.District).ThenInclude(d => d.City)
        .Include(p => p.Owner)
        .Include(p => p.Building)
        .Include(p => p.ApartmentDetail)
        .Include(p => p.LandDetail)
        .Include(p => p.ShopDetail)
        .Include(p => p.Photos.OrderBy(ph => ph.SortOrder))
        .FirstOrDefaultAsync(p => p.Id == id);

    // Copies form values onto the entity. Used by both Create and Edit.
    private async Task ApplyFormAsync(Property property, PropertyFormViewModel form, int officeId)
    {
        property.Title = form.Title;
        property.Type = form.Type;
        property.ListingType = form.ListingType;
        property.ListPrice = form.ListPrice;
        property.AreaM2 = form.AreaM2;
        property.NeighborhoodId = form.NeighborhoodId;
        property.Address = form.Address;
        property.Description = form.Description;

        // Reuse the owner if this phone number is already registered.
        var owner = await _db.People.FirstOrDefaultAsync(p => p.OfficeId == officeId && p.Phone == form.OwnerPhone);
        if (owner is null)
        {
            owner = new Person { OfficeId = officeId, FullName = form.OwnerName, Phone = form.OwnerPhone };
            _db.People.Add(owner);
        }
        property.Owner = owner;

        property.Building = form.HasBuilding ? await FindOrCreateBuildingAsync(officeId, form) : null;

        // Only the detail table that matches the type is kept.
        var isHome = form.Type is PropertyType.Apartment or PropertyType.House;
        var isLand = form.Type is PropertyType.Land or PropertyType.Field;
        var isShop = form.Type == PropertyType.Shop;

        if (!isHome && property.ApartmentDetail is not null) { _db.ApartmentDetails.Remove(property.ApartmentDetail); property.ApartmentDetail = null; }
        if (!isLand && property.LandDetail is not null) { _db.LandDetails.Remove(property.LandDetail); property.LandDetail = null; }
        if (!isShop && property.ShopDetail is not null) { _db.ShopDetails.Remove(property.ShopDetail); property.ShopDetail = null; }

        if (isHome)
        {
            var a = property.ApartmentDetail ??= new ApartmentDetail();
            a.RoomCount = form.RoomCount;
            a.LivingRoomCount = form.LivingRoomCount;
            a.BathroomCount = form.BathroomCount;
            a.Floor = form.Floor;
            a.Heating = form.Heating;
            a.MonthlyDues = form.MonthlyDues;
            a.InGatedCommunity = form.InGatedCommunity;
            a.IsFurnished = form.IsFurnished;
            a.HasElevator = form.HasElevator;
            a.HasParking = form.HasParking;
            a.HasBalcony = form.HasBalcony;
            a.EligibleForMortgage = form.EligibleForMortgage;
        }
        if (isLand)
        {
            var l = property.LandDetail ??= new LandDetail();
            l.ZoningStatus = form.ZoningStatus;
            l.FloorAreaRatio = form.FloorAreaRatio;
            l.IsSharedTitle = form.IsSharedTitle;
            l.RoadFrontageM = form.RoadFrontageM;
            l.HasWater = form.HasWater;
            l.HasElectricity = form.HasElectricity;
        }
        if (isShop)
        {
            var sd = property.ShopDetail ??= new ShopDetail();
            sd.FrontageM = form.FrontageM;
            sd.CeilingHeightM = form.CeilingHeightM;
            sd.Floor = form.Floor;
            sd.HasTenant = form.HasTenant;
            sd.CurrentMonthlyRent = form.CurrentMonthlyRent;
        }
    }

    // Units in the same building share one Building row, so damage info is entered once.
    private async Task<Building> FindOrCreateBuildingAsync(int officeId, PropertyFormViewModel form)
    {
        var address = string.IsNullOrWhiteSpace(form.BuildingAddress) ? form.Address : form.BuildingAddress.Trim();

        var building = await _db.Buildings.FirstOrDefaultAsync(b =>
            b.OfficeId == officeId && b.NeighborhoodId == form.NeighborhoodId && b.Address == address);

        if (building is null)
        {
            building = new Building { OfficeId = officeId, NeighborhoodId = form.NeighborhoodId, Address = address };
            _db.Buildings.Add(building);
        }

        // Latest entered info wins; a "Bilinmiyor" entry never overwrites known damage info.
        building.ConstructionYear = form.ConstructionYear ?? building.ConstructionYear;
        building.FloorCount = form.FloorCount ?? building.FloorCount;
        building.BuiltUnder2018Code |= form.BuiltUnder2018Code;
        building.IsRetrofitted |= form.IsRetrofitted;
        if (form.DamageStatus != DamageStatus.Unknown)
        {
            building.DamageStatus = form.DamageStatus;
            building.DamageInfoSource = form.DamageInfoSource;
            building.DamageAssessmentDate = form.DamageAssessmentDate.HasValue
                ? DateTime.SpecifyKind(form.DamageAssessmentDate.Value, DateTimeKind.Utc)
                : building.DamageAssessmentDate;
        }
        building.UpdatedAt = DateTime.UtcNow;
        return building;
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
