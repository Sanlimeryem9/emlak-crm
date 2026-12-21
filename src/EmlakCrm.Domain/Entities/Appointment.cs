using EmlakCrm.Domain.Enums;

namespace EmlakCrm.Domain.Entities;

// A property viewing ("yer gösterme") with a client.
public class Appointment : BaseEntity
{
    public int OfficeId { get; set; }

    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public int? CustomerRequestId { get; set; }
    public CustomerRequest? CustomerRequest { get; set; }

    public DateTime StartsAt { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Planned;
    public AppointmentFeedback Feedback { get; set; } = AppointmentFeedback.None;
    public string? Notes { get; set; }
}
