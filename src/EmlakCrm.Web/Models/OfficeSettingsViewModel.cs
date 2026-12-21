using System.ComponentModel.DataAnnotations;

namespace EmlakCrm.Web.Models;

public class OfficeSettingsViewModel
{
    [Required(ErrorMessage = "Ofis adı zorunlu")]
    [StringLength(150)]
    [Display(Name = "Ofis adı")]
    public string Name { get; set; } = "";

    [StringLength(30)]
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin")]
    [StringLength(150)]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(300)]
    [Display(Name = "Adres")]
    public string? Address { get; set; }

    [StringLength(50)]
    [Display(Name = "Yetki belgesi no")]
    public string? AuthorizationNumber { get; set; }

    [Range(0, 100, ErrorMessage = "0 ile 100 arasında olmalı")]
    [Display(Name = "Satış komisyonu (%)")]
    public decimal DefaultSaleCommissionRate { get; set; }

    [Range(0, 1000, ErrorMessage = "0 ile 1000 arasında olmalı")]
    [Display(Name = "Kiralama komisyonu (bir aylık kiranın %'si)")]
    public decimal DefaultRentCommissionRate { get; set; }

    [Display(Name = "Logo")]
    public IFormFile? Logo { get; set; }
}
