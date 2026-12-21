using System.Diagnostics;
using EmlakCrm.Data;
using EmlakCrm.Domain.Enums;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var active = _db.Properties.Where(p => p.Status == PropertyStatus.Active);
        var model = new DashboardViewModel
        {
            ActiveListings = await active.CountAsync(),
            ForSale = await active.CountAsync(p => p.ListingType == ListingType.Sale),
            ForRent = await active.CountAsync(p => p.ListingType == ListingType.Rent),
            People = await _db.People.CountAsync(),
            Latest = await _db.Properties
                .Include(p => p.Neighborhood).ThenInclude(n => n.District)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync(),
            OpenRequests = await _db.CustomerRequests.CountAsync(r => r.IsOpen),
            Upcoming = await _db.Appointments
                .Include(a => a.Person)
                .Include(a => a.Property)
                .Where(a => a.Status == AppointmentStatus.Planned && a.StartsAt >= TurkeyTime.TodayStartUtc)
                .OrderBy(a => a.StartsAt)
                .Take(5)
                .ToListAsync()
        };
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
