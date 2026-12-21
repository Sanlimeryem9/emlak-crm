using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Services;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

// Customer requests ("talepler") and their matching properties.
public class RequestsController : Controller
{
    private const string DefaultCity = "Kahramanmaraş";
    private readonly AppDbContext _db;
    private readonly MatchingService _matching;

    public RequestsController(AppDbContext db, MatchingService matching)
    {
        _db = db;
        _matching = matching;
    }

    // GET /Requests?closed=true
    public async Task<IActionResult> Index(bool closed = false)
    {
        var requests = await _db.CustomerRequests
            .Include(r => r.Person)
            .Include(r => r.District)
            .Where(r => r.IsOpen == !closed)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        // Match counts for the list (fine for an office-sized portfolio).
        var counts = new Dictionary<int, int>();
        foreach (var r in requests)
            counts[r.Id] = (await _matching.FindPropertiesAsync(r)).Count;

        ViewBag.Counts = counts;
        ViewBag.Closed = closed;
        return View(requests);
    }

    // GET /Requests/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var request = await _db.CustomerRequests
            .Include(r => r.Person)
            .Include(r => r.District)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (request is null) return NotFound();

        ViewBag.Matches = await _matching.FindPropertiesAsync(request);
        return View(request);
    }

    // GET /Requests/Create?personId=3
    public async Task<IActionResult> Create(int? personId)
    {
        var form = new RequestFormViewModel();
        if (personId is { } pid && await _db.People.FindAsync(pid) is { } person)
        {
            form.ClientName = person.FullName;
            form.ClientPhone = person.Phone;
        }
        await FillDistrictsAsync();
        return View("Form", form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RequestFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await FillDistrictsAsync();
            return View("Form", form);
        }

        var officeId = await OfficeSeeder.EnsureDefaultOfficeAsync(_db);
        var request = new CustomerRequest
        {
            OfficeId = officeId,
            Person = await PersonLookup.FindOrCreateAsync(_db, officeId, form.ClientName, form.ClientPhone)
        };
        form.ApplyTo(request);
        _db.CustomerRequests.Add(request);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Talep kaydedildi. Uygun mülkler aşağıda.";
        return RedirectToAction(nameof(Details), new { id = request.Id });
    }

    // GET /Requests/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var request = await _db.CustomerRequests.Include(r => r.Person).FirstOrDefaultAsync(r => r.Id == id);
        if (request is null) return NotFound();

        await FillDistrictsAsync();
        return View("Form", RequestFormViewModel.FromEntity(request));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RequestFormViewModel form)
    {
        var request = await _db.CustomerRequests.FindAsync(id);
        if (request is null) return NotFound();

        form.Id = id;
        if (!ModelState.IsValid)
        {
            await FillDistrictsAsync();
            return View("Form", form);
        }

        request.Person = await PersonLookup.FindOrCreateAsync(_db, request.OfficeId, form.ClientName, form.ClientPhone);
        form.ApplyTo(request);
        request.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Talep güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Requests/Toggle/5 — close or reopen
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var request = await _db.CustomerRequests.FindAsync(id);
        if (request is null) return NotFound();

        request.IsOpen = !request.IsOpen;
        request.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = request.IsOpen ? "Talep yeniden açıldı." : "Talep kapatıldı.";
        return RedirectToAction(nameof(Details), new { id });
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
