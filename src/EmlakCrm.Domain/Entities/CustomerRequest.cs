using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Domain.Entities;

// What a buyer or tenant is looking for ("talep"). Used to match properties.
public class CustomerRequest : BaseEntity
{
    public int OfficeId { get; set; }

    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public ListingType ListingType { get; set; }
    public PropertyType? PropertyType { get; set; }

    // Null means "anywhere in the city".
    public int? DistrictId { get; set; }
    public District? District { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public decimal? MinAreaM2 { get; set; }
    public int? MinRoomCount { get; set; }

    // Earthquake filters
    public bool OnlyUndamaged { get; set; }       // only "Hasarsız" or "Az hasarlı" buildings
    public bool OnlyDocumentedDamage { get; set; } // damage info must come from a document
    public bool OnlyBuiltAfter2018 { get; set; }

    public string? Notes { get; set; }
    public bool IsOpen { get; set; } = true;
}
