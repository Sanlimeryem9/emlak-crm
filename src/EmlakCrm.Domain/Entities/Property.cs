using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Domain.Entities;

// Fields shared by every property type. Type-specific details
// (apartment, land, shop) will live in separate one-to-one tables.
public class Property : BaseEntity
{
    public int OfficeId { get; set; }

    // Type and status
    public PropertyType Type { get; set; }
    public ListingType ListingType { get; set; }
    public PropertyStatus Status { get; set; } = PropertyStatus.Active;

    // Listing
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal ListPrice { get; set; }
    public decimal AreaM2 { get; set; }

    // Location
    public int NeighborhoodId { get; set; }
    public Neighborhood Neighborhood { get; set; } = null!;
    public required string Address { get; set; }
    public string? Block { get; set; }   // ada
    public string? Parcel { get; set; }  // parsel

    // Building (null for land and fields)
    public int? BuildingId { get; set; }
    public Building? Building { get; set; }

    // Owner
    public int OwnerId { get; set; }
    public Person Owner { get; set; } = null!;

    // Type-specific details (only one is filled, based on Type)
    public ApartmentDetail? ApartmentDetail { get; set; }
    public LandDetail? LandDetail { get; set; }
    public ShopDetail? ShopDetail { get; set; }

    public List<PropertyPhoto> Photos { get; set; } = new();
}
