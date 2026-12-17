namespace EmlakCrm.Domain.Entities;

// Il (province). Seeded once for all of Turkey; shared by every office.
public class City
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public ICollection<District> Districts { get; set; } = new List<District>();
}
