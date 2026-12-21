using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;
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
            .Include(p => p.Building)
            .Include(p => p.ApartmentDetail)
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

        if (form.HasBuilding)
            property.Building = await FindOrCreateBuildingAsync(officeId, form);

        switch (form.Type)
        {
            case PropertyType.Apartment:
            case PropertyType.House:
                property.ApartmentDetail = new ApartmentDetail
                {
                    RoomCount = form.RoomCount,
                    LivingRoomCount = form.LivingRoomCount,
                    BathroomCount = form.BathroomCount,
                    Floor = form.Floor,
                    Heating = form.Heating,
                    MonthlyDues = form.MonthlyDues,
                    InGatedCommunity = form.InGatedCommunity,
                    IsFurnished = form.IsFurnished,
                    HasElevator = form.HasElevator,
                    HasParking = form.HasParking,
                    HasBalcony = form.HasBalcony,
                    EligibleForMortgage = form.EligibleForMortgage
                };
                break;
            case PropertyType.Land:
            case PropertyType.Field:
                property.LandDetail = new LandDetail
                {
                    ZoningStatus = form.ZoningStatus,
                    FloorAreaRatio = form.FloorAreaRatio,
                    IsSharedTitle = form.IsSharedTitle,
                    RoadFrontageM = form.RoadFrontageM,
                    HasWater = form.HasWater,
                    HasElectricity = form.HasElectricity
                };
                break;
            case PropertyType.Shop:
                property.ShopDetail = new ShopDetail
                {
                    FrontageM = form.FrontageM,
                    CeilingHeightM = form.CeilingHeightM,
                    Floor = form.Floor,
                    HasTenant = form.HasTenant,
                    CurrentMonthlyRent = form.CurrentMonthlyRent
                };
                break;
        }

        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Mülk kaydedildi.";
        return RedirectToAction(nameof(Index));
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
