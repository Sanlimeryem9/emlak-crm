using System.Text.Json;
using EmlakCrm.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Data.Seed;

// Loads all provinces, districts and neighborhoods of Turkey (81 / 973 / 73,305)
// from an embedded JSON file. Runs only when the Cities table is empty.
// Data source: turkey-neighbourhoods by Murat Gozel (MIT), see turkey-locations.LICENSE.
public static class LocationSeeder
{
    private record DistrictDto(string Name, List<string> Neighborhoods);
    private record CityDto(int Code, string Name, List<DistrictDto> Districts);

    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Cities.AnyAsync())
            return;

        var assembly = typeof(LocationSeeder).Assembly;
        await using var stream = assembly.GetManifestResourceStream("EmlakCrm.Data.Seed.turkey-locations.json")
            ?? throw new InvalidOperationException("Embedded location seed file not found.");

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var cities = await JsonSerializer.DeserializeAsync<List<CityDto>>(stream, options) ?? new();

        foreach (var c in cities)
        {
            var city = new City { Name = c.Name };
            foreach (var d in c.Districts)
            {
                var district = new District { Name = d.Name, City = city };
                foreach (var n in d.Neighborhoods)
                    district.Neighborhoods.Add(new Neighborhood { Name = n, District = district });
                city.Districts.Add(district);
            }
            db.Cities.Add(city);
        }

        // One SaveChanges per run; EF batches the inserts.
        await db.SaveChangesAsync();
    }
}
