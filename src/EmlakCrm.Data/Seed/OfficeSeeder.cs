using EmlakCrm.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Data.Seed;

// Until login and multi-office support arrive, the app works with one default office.
public static class OfficeSeeder
{
    public static async Task<int> EnsureDefaultOfficeAsync(AppDbContext db)
    {
        var office = await db.Offices.OrderBy(o => o.Id).FirstOrDefaultAsync();
        if (office is not null)
            return office.Id;

        office = new Office { Name = "Merkez Ofis" };
        db.Offices.Add(office);
        await db.SaveChangesAsync();
        return office.Id;
    }
}
