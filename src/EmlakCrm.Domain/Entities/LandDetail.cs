namespace EmlakCrm.Domain.Entities;

// Extra fields for land (arsa) and fields (tarla). One-to-one with Property.
public class LandDetail
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public string? ZoningStatus { get; set; }   // imar durumu (konut, ticari, tarim...)
    public decimal? FloorAreaRatio { get; set; } // emsal / KAKS
    public bool IsSharedTitle { get; set; }     // hisseli tapu
    public decimal? RoadFrontageM { get; set; } // yola cephe (m)
    public bool HasWater { get; set; }
    public bool HasElectricity { get; set; }
}
