using EmlakCrm.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Web.Controllers;

// Small JSON endpoints that fill the district / neighborhood dropdowns.
public class LocationsController : Controller
{
    private readonly AppDbContext _db;

    public LocationsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Neighborhoods(int districtId)
    {
        var list = await _db.Neighborhoods
            .Where(n => n.DistrictId == districtId)
            .OrderBy(n => n.Name)
            .Select(n => new { n.Id, n.Name })
            .ToListAsync();
        return Json(list);
    }
}
