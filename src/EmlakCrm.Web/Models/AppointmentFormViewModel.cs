using System.ComponentModel.DataAnnotations;
using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Web.Models;

public class AppointmentFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Mülk seçin")]
    [Display(Name = "Mülk")]
    public int PropertyId { get; set; }

    [Required(ErrorMessage = "Müşterinin adı zorunlu")]
    [StringLength(150)]
    [Display(Name = "Müşteri")]
    public string ClientName { get; set; } = "";

    [Required(ErrorMessage = "Telefon zorunlu")]
    [Phone(ErrorMessage = "Geçerli bir telefon girin")]
    [Display(Name = "Telefon")]
    public string ClientPhone { get; set; } = "";

    public int? CustomerRequestId { get; set; }

    [Required(ErrorMessage = "Tarih ve saat seçin")]
    [Display(Name = "Tarih ve saat")]
    public DateTime? StartsAt { get; set; }

    [Display(Name = "Durum")]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Planned;

    [Display(Name = "Müşterinin görüşü")]
    public AppointmentFeedback Feedback { get; set; } = AppointmentFeedback.None;

    [Display(Name = "Notlar")]
    public string? Notes { get; set; }
}
