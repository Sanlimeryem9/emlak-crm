using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

// Query-string filters for the property list.
public class PropertyFilter
{
    public string? Q { get; set; }
    public PropertyType? Type { get; set; }
    public ListingType? Listing { get; set; }
    public PropertyStatus? Status { get; set; }
    public DamageStatus? Damage { get; set; }
    public bool SafeOnly { get; set; }

    public bool IsEmpty => string.IsNullOrWhiteSpace(Q) && Type is null && Listing is null
                           && Status is null && Damage is null && !SafeOnly;
}
