using EmlakCrm.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Data.Seed;

// Until login and multi-office support arrive, the app works with one default office.
public static class OfficeSeeder
{
    private const string DefaultName = "Şanlı Gayrimenkul Danışmanlığı";
    private const string PlaceholderName = "Merkez Ofis";

    public static async Task<int> EnsureDefaultOfficeAsync(AppDbContext db)
    {
        var office = await db.Offices.OrderBy(o => o.Id).FirstOrDefaultAsync();
        if (office is not null)
        {
            // Early versions created a placeholder name; replace it once.
            if (office.Name == PlaceholderName)
            {
                office.Name = DefaultName;
                await db.SaveChangesAsync();
            }
            return office.Id;
        }

        office = new Office { Name = DefaultName };
        db.Offices.Add(office);
        await db.SaveChangesAsync();
        return office.Id;
    }
}
