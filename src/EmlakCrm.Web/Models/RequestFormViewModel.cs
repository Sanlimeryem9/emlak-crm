using System.ComponentModel.DataAnnotations;
using EmlakCrm.Domain.Entities;
using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

public class RequestFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Müşterinin adı zorunlu")]
    [StringLength(150)]
    [Display(Name = "Müşteri")]
    public string ClientName { get; set; } = "";

    [Required(ErrorMessage = "Telefon zorunlu")]
    [Phone(ErrorMessage = "Geçerli bir telefon girin")]
    [Display(Name = "Telefon")]
    public string ClientPhone { get; set; } = "";

    [Display(Name = "Satılık / Kiralık")]
    public ListingType ListingType { get; set; } = ListingType.Sale;

    [Display(Name = "Mülk türü")]
    public PropertyType? PropertyType { get; set; } = Domain.Enums.PropertyType.Apartment;

    [Display(Name = "İlçe")]
    public int? DistrictId { get; set; }

    [Range(0, 1_000_000_000_000)] [Display(Name = "En az fiyat (TL)")] public decimal? MinPrice { get; set; }
    [Range(0, 1_000_000_000_000)] [Display(Name = "En fazla fiyat (TL)")] public decimal? MaxPrice { get; set; }
    [Range(0, 10_000_000)] [Display(Name = "En az m²")] public decimal? MinAreaM2 { get; set; }
    [Range(0, 20)] [Display(Name = "En az oda")] public int? MinRoomCount { get; set; }

    [Display(Name = "Sadece hasarsız / az hasarlı binalar")]
    public bool OnlyUndamaged { get; set; } = true;

    [Display(Name = "Hasar bilgisi belgeli olsun")]
    public bool OnlyDocumentedDamage { get; set; }

    [Display(Name = "2018 yönetmeliğine göre yapılmış olsun")]
    public bool OnlyBuiltAfter2018 { get; set; }

    [Display(Name = "Notlar")]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (MinPrice is { } min && MaxPrice is { } max && min > max)
            yield return new ValidationResult("En az fiyat, en fazla fiyattan büyük olamaz.", new[] { nameof(MinPrice) });
    }

    public void ApplyTo(CustomerRequest r)
    {
        r.ListingType = ListingType;
        r.PropertyType = PropertyType;
        r.DistrictId = DistrictId is > 0 ? DistrictId : null;
        r.MinPrice = MinPrice;
        r.MaxPrice = MaxPrice;
        r.MinAreaM2 = MinAreaM2;
        r.MinRoomCount = MinRoomCount is > 0 ? MinRoomCount : null;
        r.OnlyUndamaged = OnlyUndamaged;
        r.OnlyDocumentedDamage = OnlyDocumentedDamage;
        r.OnlyBuiltAfter2018 = OnlyBuiltAfter2018;
        r.Notes = Notes;
    }

    public static RequestFormViewModel FromEntity(CustomerRequest r) => new()
    {
        Id = r.Id,
        ClientName = r.Person.FullName,
        ClientPhone = r.Person.Phone,
        ListingType = r.ListingType,
        PropertyType = r.PropertyType,
        DistrictId = r.DistrictId,
        MinPrice = r.MinPrice,
        MaxPrice = r.MaxPrice,
        MinAreaM2 = r.MinAreaM2,
        MinRoomCount = r.MinRoomCount,
        OnlyUndamaged = r.OnlyUndamaged,
        OnlyDocumentedDamage = r.OnlyDocumentedDamage,
        OnlyBuiltAfter2018 = r.OnlyBuiltAfter2018,
        Notes = r.Notes
    };
}
