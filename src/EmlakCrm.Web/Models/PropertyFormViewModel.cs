using System.ComponentModel.DataAnnotations;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

public class PropertyFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık zorunlu")]
    [StringLength(200)]
    [Display(Name = "İlan başlığı")]
    public string Title { get; set; } = "";

    [Display(Name = "Mülk türü")]
    public PropertyType Type { get; set; } = PropertyType.Apartment;

    [Display(Name = "İlan tipi")]
    public ListingType ListingType { get; set; } = ListingType.Sale;

    [Range(1, 1_000_000_000_000, ErrorMessage = "Geçerli bir fiyat girin")]
    [Display(Name = "Fiyat (TL)")]
    public decimal ListPrice { get; set; }

    [Range(1, 10_000_000, ErrorMessage = "Geçerli bir metrekare girin")]
    [Display(Name = "Alan (m²)")]
    public decimal AreaM2 { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "İlçe seçin")]
    [Display(Name = "İlçe")]
    public int DistrictId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Mahalle seçin")]
    [Display(Name = "Mahalle")]
    public int NeighborhoodId { get; set; }

    [Required(ErrorMessage = "Adres zorunlu")]
    [StringLength(300)]
    [Display(Name = "Adres")]
    public string Address { get; set; } = "";

    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Mülk sahibinin adı zorunlu")]
    [Display(Name = "Mülk sahibi")]
    public string OwnerName { get; set; } = "";

    [Required(ErrorMessage = "Telefon zorunlu")]
    [Phone]
    [Display(Name = "Sahibinin telefonu")]
    public string OwnerPhone { get; set; } = "";

    // ---------- Building (apartment, house, shop) ----------
    [StringLength(300)]
    [Display(Name = "Bina adı / adresi")]
    public string? BuildingAddress { get; set; }

    [Range(1900, 2100, ErrorMessage = "Geçerli bir yıl girin")]
    [Display(Name = "Yapım yılı")]
    public int? ConstructionYear { get; set; }

    [Range(1, 100, ErrorMessage = "Geçerli bir kat sayısı girin")]
    [Display(Name = "Binanın kat sayısı")]
    public int? FloorCount { get; set; }

    [Display(Name = "2018 Deprem Yönetmeliği'ne göre yapıldı")]
    public bool BuiltUnder2018Code { get; set; }

    [Display(Name = "Güçlendirme yapıldı")]
    public bool IsRetrofitted { get; set; }

    [Display(Name = "Hasar durumu")]
    public DamageStatus DamageStatus { get; set; } = DamageStatus.Unknown;

    [Display(Name = "Bilginin kaynağı")]
    public InfoSource DamageInfoSource { get; set; } = InfoSource.Unknown;

    [DataType(DataType.Date)]
    [Display(Name = "Hasar tespit tarihi")]
    public DateTime? DamageAssessmentDate { get; set; }

    // ---------- Apartment / house ----------
    [Range(0, 20)] [Display(Name = "Oda")] public int RoomCount { get; set; } = 3;
    [Range(0, 5)] [Display(Name = "Salon")] public int LivingRoomCount { get; set; } = 1;
    [Range(0, 10)] [Display(Name = "Banyo")] public int BathroomCount { get; set; } = 1;
    [Range(-5, 100)] [Display(Name = "Bulunduğu kat")] public int? Floor { get; set; }
    [Display(Name = "Isıtma")] public HeatingType Heating { get; set; } = HeatingType.Unknown;
    [Display(Name = "Aidat (TL)")] public decimal? MonthlyDues { get; set; }
    [Display(Name = "Site içinde")] public bool InGatedCommunity { get; set; }
    [Display(Name = "Eşyalı")] public bool IsFurnished { get; set; }
    [Display(Name = "Asansör")] public bool HasElevator { get; set; }
    [Display(Name = "Otopark")] public bool HasParking { get; set; }
    [Display(Name = "Balkon")] public bool HasBalcony { get; set; }
    [Display(Name = "Krediye uygun")] public bool EligibleForMortgage { get; set; }

    // ---------- Land / field ----------
    [StringLength(100)] [Display(Name = "İmar durumu")] public string? ZoningStatus { get; set; }
    [Display(Name = "Emsal (KAKS)")] public decimal? FloorAreaRatio { get; set; }
    [Display(Name = "Hisseli tapu")] public bool IsSharedTitle { get; set; }
    [Display(Name = "Yola cephe (m)")] public decimal? RoadFrontageM { get; set; }
    [Display(Name = "Su var")] public bool HasWater { get; set; }
    [Display(Name = "Elektrik var")] public bool HasElectricity { get; set; }

    // ---------- Shop ----------
    [Display(Name = "Cephe genişliği (m)")] public decimal? FrontageM { get; set; }
    [Display(Name = "Tavan yüksekliği (m)")] public decimal? CeilingHeightM { get; set; }
    [Display(Name = "Şu an kiracı var")] public bool HasTenant { get; set; }
    [Display(Name = "Mevcut kira (TL)")] public decimal? CurrentMonthlyRent { get; set; }

    public bool HasBuilding => Type is PropertyType.Apartment or PropertyType.House or PropertyType.Shop;

    public static PropertyFormViewModel FromEntity(Property p)
    {
        var m = new PropertyFormViewModel
        {
            Id = p.Id,
            Title = p.Title,
            Type = p.Type,
            ListingType = p.ListingType,
            ListPrice = p.ListPrice,
            AreaM2 = p.AreaM2,
            DistrictId = p.Neighborhood.DistrictId,
            NeighborhoodId = p.NeighborhoodId,
            Address = p.Address,
            Description = p.Description,
            OwnerName = p.Owner.FullName,
            OwnerPhone = p.Owner.Phone
        };

        if (p.Building is { } b)
        {
            m.BuildingAddress = b.Address;
            m.ConstructionYear = b.ConstructionYear;
            m.FloorCount = b.FloorCount;
            m.BuiltUnder2018Code = b.BuiltUnder2018Code;
            m.IsRetrofitted = b.IsRetrofitted;
            m.DamageStatus = b.DamageStatus;
            m.DamageInfoSource = b.DamageInfoSource;
            m.DamageAssessmentDate = b.DamageAssessmentDate;
        }
        if (p.ApartmentDetail is { } a)
        {
            m.RoomCount = a.RoomCount;
            m.LivingRoomCount = a.LivingRoomCount;
            m.BathroomCount = a.BathroomCount;
            m.Floor = a.Floor;
            m.Heating = a.Heating;
            m.MonthlyDues = a.MonthlyDues;
            m.InGatedCommunity = a.InGatedCommunity;
            m.IsFurnished = a.IsFurnished;
            m.HasElevator = a.HasElevator;
            m.HasParking = a.HasParking;
            m.HasBalcony = a.HasBalcony;
            m.EligibleForMortgage = a.EligibleForMortgage;
        }
        if (p.LandDetail is { } l)
        {
            m.ZoningStatus = l.ZoningStatus;
            m.FloorAreaRatio = l.FloorAreaRatio;
            m.IsSharedTitle = l.IsSharedTitle;
            m.RoadFrontageM = l.RoadFrontageM;
            m.HasWater = l.HasWater;
            m.HasElectricity = l.HasElectricity;
        }
        if (p.ShopDetail is { } s)
        {
            m.FrontageM = s.FrontageM;
            m.CeilingHeightM = s.CeilingHeightM;
            m.Floor = s.Floor;
            m.HasTenant = s.HasTenant;
            m.CurrentMonthlyRent = s.CurrentMonthlyRent;
        }
        return m;
    }
}
