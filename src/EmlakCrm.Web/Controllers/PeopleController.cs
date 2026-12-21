using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

public class PeopleController : Controller
{
    private readonly AppDbContext _db;

    public PeopleController(AppDbContext db) => _db = db;

    // GET /People?q=
    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.People.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(p => p.FullName.ToLower().Contains(term)
                                  || p.Phone.Contains(term)
                                  || (p.Email != null && p.Email.ToLower().Contains(term)));
        }

        var people = await query
            .OrderBy(p => p.FullName)
            .Select(p => new PersonListItem(p, _db.Properties.Count(x => x.OwnerId == p.Id)))
            .ToListAsync();

        ViewBag.Q = q;
        return View(people);
    }

    // GET /People/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var person = await _db.People.FindAsync(id);
        if (person is null) return NotFound();

        ViewBag.Properties = await _db.Properties
            .Include(p => p.Neighborhood).ThenInclude(n => n.District)
            .Include(p => p.Building)
            .Where(p => p.OwnerId == id)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        ViewBag.Requests = await _db.CustomerRequests
            .Include(r => r.District)
            .Where(r => r.PersonId == id)
            .OrderByDescending(r => r.IsOpen).ThenByDescending(r => r.CreatedAt)
            .ToListAsync();
        ViewBag.Appointments = await _db.Appointments
            .Include(a => a.Property)
            .Where(a => a.PersonId == id)
            .OrderByDescending(a => a.StartsAt)
            .ToListAsync();
        return View(person);
    }

    // GET /People/Create
    public IActionResult Create() => View("Form", new PersonFormViewModel());

    // POST /People/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PersonFormViewModel form)
    {
        var officeId = await OfficeSeeder.EnsureDefaultOfficeAsync(_db);
        await CheckDuplicatePhoneAsync(officeId, form);
        if (!ModelState.IsValid) return View("Form", form);

        var person = new Person
        {
            OfficeId = officeId,
            FullName = form.FullName.Trim(),
            Phone = form.Phone.Trim(),
            Email = form.Email?.Trim(),
            Notes = form.Notes
        };
        _db.People.Add(person);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Kişi kaydedildi.";
        return RedirectToAction(nameof(Details), new { id = person.Id });
    }

    // GET /People/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.People.FindAsync(id);
        if (p is null) return NotFound();

        return View("Form", new PersonFormViewModel
        {
            Id = p.Id, FullName = p.FullName, Phone = p.Phone, Email = p.Email, Notes = p.Notes
        });
    }

    // POST /People/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PersonFormViewModel form)
    {
        var person = await _db.People.FindAsync(id);
        if (person is null) return NotFound();

        form.Id = id;
        await CheckDuplicatePhoneAsync(person.OfficeId, form);
        if (!ModelState.IsValid) return View("Form", form);

        person.FullName = form.FullName.Trim();
        person.Phone = form.Phone.Trim();
        person.Email = form.Email?.Trim();
        person.Notes = form.Notes;
        person.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Değişiklikler kaydedildi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // One phone number = one person in the office, so owners are not duplicated.
    private async Task CheckDuplicatePhoneAsync(int officeId, PersonFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Phone)) return;
        var phone = form.Phone.Trim();
        var exists = await _db.People.AnyAsync(p => p.OfficeId == officeId && p.Phone == phone && p.Id != form.Id);
        if (exists)
            ModelState.AddModelError(nameof(form.Phone), "Bu telefon numarası başka bir kişide kayıtlı.");
    }
}
