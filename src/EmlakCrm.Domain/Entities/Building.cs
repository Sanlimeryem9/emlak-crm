using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Domain.Entities;

public class Building : BaseEntity
{
    public int OfficeId { get; set; }

    // Location
    public int NeighborhoodId { get; set; }
    public Neighborhood Neighborhood { get; set; } = null!;
    public required string Address { get; set; }
    public string? Block { get; set; }   // ada
    public string? Parcel { get; set; }  // parsel

    // Structure
    public int? ConstructionYear { get; set; }
    public int? FloorCount { get; set; }
    public bool BuiltUnder2018Code { get; set; }
    public bool IsRetrofitted { get; set; }

    // Earthquake damage assessment
    public DamageStatus DamageStatus { get; set; } = DamageStatus.Unknown;
    public DateTime? DamageAssessmentDate { get; set; }
    public InfoSource DamageInfoSource { get; set; } = InfoSource.Unknown;
    public string? DamageDocumentPath { get; set; }
}