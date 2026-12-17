namespace EmlakCrm.Domain.Entities;

// Ilce (district), e.g. Onikisubat.
public class District
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public ICollection<Neighborhood> Neighborhoods { get; set; } = new List<Neighborhood>();
}
