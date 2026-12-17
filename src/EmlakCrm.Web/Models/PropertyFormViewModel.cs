using System.ComponentModel.DataAnnotations;
using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

public class PropertyFormViewModel
{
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
}
