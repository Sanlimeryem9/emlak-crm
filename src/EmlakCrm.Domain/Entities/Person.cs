namespace EmlakCrm.Domain.Entities;

public class Person : BaseEntity
{
    public int OfficeId { get; set; }

    public required string FullName { get; set; }
    public required string Phone { get; set; }
    public string? Email { get; set; }
    public string? Notes { get; set; }
}