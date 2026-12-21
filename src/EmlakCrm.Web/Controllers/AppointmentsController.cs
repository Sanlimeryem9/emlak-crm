using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;
using EmlakCrm.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

// Property viewings ("yer gösterme") and the printable viewing form.
public class AppointmentsController : Controller
{
    private readonly AppDbContext _db;

    public AppointmentsController(AppDbContext db) => _db = db;

    // GET /Appointments?past=true
    public async Task<IActionResult> Index(bool past = false)
    {
        var todayUtc = TurkeyTime.TodayStartUtc;
        var query = _db.Appointments
            .Include(a => a.Property).ThenInclude(p => p.Neighborhood)
            .Include(a => a.Person)
            .AsQueryable();

        query = past
            ? query.Where(a => a.StartsAt < todayUtc || a.Status != AppointmentStatus.Planned).OrderByDescending(a => a.StartsAt)
            : query.Where(a => a.StartsAt >= todayUtc && a.Status == AppointmentStatus.Planned).OrderBy(a => a.StartsAt);

        ViewBag.Past = past;
        return View(await query.Take(200).ToListAsync());
    }

    // GET /Appointments/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var a = await LoadAsync(id);
        return a is null ? NotFound() : View(a);
    }

    // GET /Appointments/Create?propertyId=1&personId=2&requestId=3
    public async Task<IActionResult> Create(int? propertyId, int? personId, int? requestId)
    {
        var form = new AppointmentFormViewModel
        {
            PropertyId = propertyId ?? 0,
            CustomerRequestId = requestId,
            StartsAt = TurkeyTime.Now.Date.AddDays(1).AddHours(11)
        };
        if (personId is { } pid && await _db.People.FindAsync(pid) is { } person)
        {
            form.ClientName = person.FullName;
            form.ClientPhone = person.Phone;
        }
        await FillPropertiesAsync(form.PropertyId);
        return View("Form", form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await FillPropertiesAsync(form.PropertyId);
            return View("Form", form);
        }

        var officeId = await OfficeSeeder.EnsureDefaultOfficeAsync(_db);
        var appointment = new Appointment
        {
            OfficeId = officeId,
            PropertyId = form.PropertyId,
            Person = await PersonLookup.FindOrCreateAsync(_db, officeId, form.ClientName, form.ClientPhone),
            CustomerRequestId = form.CustomerRequestId,
            StartsAt = TurkeyTime.ToUtc(form.StartsAt!.Value),
            Notes = form.Notes
        };
        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Randevu oluşturuldu. Yer gösterme belgesini yazdırabilirsiniz.";
        return RedirectToAction(nameof(Details), new { id = appointment.Id });
    }

    // GET /Appointments/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var a = await LoadAsync(id);
        if (a is null) return NotFound();

        await FillPropertiesAsync(a.PropertyId);
        return View("Form", new AppointmentFormViewModel
        {
            Id = a.Id,
            PropertyId = a.PropertyId,
            ClientName = a.Person.FullName,
            ClientPhone = a.Person.Phone,
            CustomerRequestId = a.CustomerRequestId,
            StartsAt = TurkeyTime.ToLocal(a.StartsAt),
            Status = a.Status,
            Feedback = a.Feedback,
            Notes = a.Notes
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AppointmentFormViewModel form)
    {
        var a = await _db.Appointments.FindAsync(id);
        if (a is null) return NotFound();

        form.Id = id;
        if (!ModelState.IsValid)
        {
            await FillPropertiesAsync(form.PropertyId);
            return View("Form", form);
        }

        a.PropertyId = form.PropertyId;
        a.Person = await PersonLookup.FindOrCreateAsync(_db, a.OfficeId, form.ClientName, form.ClientPhone);
        a.StartsAt = TurkeyTime.ToUtc(form.StartsAt!.Value);
        a.Status = form.Status;
        a.Feedback = form.Feedback;
        a.Notes = form.Notes;
        a.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Randevu güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Appointments/Result/5 — quick "after the viewing" update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Result(int id, AppointmentStatus status, AppointmentFeedback feedback, string? notes)
    {
        var a = await _db.Appointments.FindAsync(id);
        if (a is null) return NotFound();

        a.Status = status;
        a.Feedback = feedback;
        if (!string.IsNullOrWhiteSpace(notes)) a.Notes = notes;
        a.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Görüşme sonucu kaydedildi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET /Appointments/Print/5 — printable "Yer Gösterme Belgesi"
    public async Task<IActionResult> Print(int id)
    {
        var a = await LoadAsync(id);
        if (a is null) return NotFound();

        ViewBag.Office = await _db.Offices.FindAsync(a.OfficeId);
        return View(a);
    }

    private Task<Appointment?> LoadAsync(int id) => _db.Appointments
        .Include(a => a.Property).ThenInclude(p => p.Neighborhood).ThenInclude(n => n.District).ThenInclude(d => d.City)
        .Include(a => a.Property).ThenInclude(p => p.Owner)
        .Include(a => a.Property).ThenInclude(p => p.Building)
        .Include(a => a.Property).ThenInclude(p => p.ApartmentDetail)
        .Include(a => a.Person)
        .Include(a => a.CustomerRequest)
        .FirstOrDefaultAsync(a => a.Id == id);

    private async Task FillPropertiesAsync(int selectedId)
    {
        var list = await _db.Properties
            .Include(p => p.Neighborhood)
            .Where(p => p.Status == PropertyStatus.Active || p.Id == selectedId)
            .OrderBy(p => p.Title)
            .Select(p => new { p.Id, Text = p.Title + " — " + p.Neighborhood.Name })
            .ToListAsync();
        ViewBag.Properties = new SelectList(list, "Id", "Text", selectedId);
    }
}
