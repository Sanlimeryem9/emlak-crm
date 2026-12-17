namespace EmlakCrm.Domain.Entities;

// Extra fields for shops (dukkan). One-to-one with Property.
public class ShopDetail
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public decimal? FrontageM { get; set; }       // cephe genisligi (m)
    public decimal? CeilingHeightM { get; set; }  // tavan yuksekligi (m)
    public int? Floor { get; set; }
    public bool HasTenant { get; set; }           // su an kiraci var mi
    public decimal? CurrentMonthlyRent { get; set; }
}
