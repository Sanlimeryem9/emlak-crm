using System.ComponentModel.DataAnnotations;

namespace EmlakCrm.Web.Models;

public class PersonFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunlu")]
    [StringLength(150)]
    [Display(Name = "Ad soyad")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Telefon zorunlu")]
    [Phone(ErrorMessage = "Geçerli bir telefon girin")]
    [StringLength(30)]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin")]
    [StringLength(150)]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [Display(Name = "Notlar")]
    public string? Notes { get; set; }
}
