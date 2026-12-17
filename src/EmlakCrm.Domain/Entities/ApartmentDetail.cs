using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Domain.Entities;

// Extra fields for apartments and houses. One-to-one with Property:
// PropertyId is both the primary key and the foreign key.
public class ApartmentDetail
{
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public int RoomCount { get; set; }        // 3 in "3+1"
    public int LivingRoomCount { get; set; }  // 1 in "3+1"
    public int BathroomCount { get; set; }
    public int? Floor { get; set; }           // floor the unit is on
    public HeatingType Heating { get; set; } = HeatingType.Unknown;
    public decimal? MonthlyDues { get; set; } // aidat

    public bool InGatedCommunity { get; set; } // site icinde
    public bool IsFurnished { get; set; }
    public bool HasElevator { get; set; }
    public bool HasParking { get; set; }
    public bool HasBalcony { get; set; }
    public bool EligibleForMortgage { get; set; } // krediye uygun
}
