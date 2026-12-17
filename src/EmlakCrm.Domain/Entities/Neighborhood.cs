namespace EmlakCrm.Domain.Entities;

// Mahalle (neighborhood).
public class Neighborhood
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public int DistrictId { get; set; }
    public District District { get; set; } = null!;
}
