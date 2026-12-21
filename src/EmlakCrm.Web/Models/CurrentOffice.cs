using EmlakCrm.Data;
using EmlakCrm.Data.Seed;
using EmlakCrm.Domain.Entities;

namespace EmlakCrm.Web.Models;

// The office the app is working for. Loaded once per request (layout, documents, settings).
public class CurrentOffice
{
    private readonly AppDbContext _db;
    private Office? _office;

    public CurrentOffice(AppDbContext db) => _db = db;

    public async Task<Office> GetAsync()
    {
        if (_office is not null) return _office;
        var id = await OfficeSeeder.EnsureDefaultOfficeAsync(_db);
        _office = (await _db.Offices.FindAsync(id))!;
        return _office;
    }
}
