namespace EmlakCrm.Domain.Entities;

public class Office : BaseEntity
{
    public required string Name { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }

    // "Taşınmaz Ticareti Yetki Belgesi" number, printed on documents.
    public string? AuthorizationNumber { get; set; }

    // Default commission rates; the actual rate is stored on each deal.
    // Sale: percent of the sale price. Rent: percent of one month's rent.
    public decimal DefaultSaleCommissionRate { get; set; } = 2;
    public decimal DefaultRentCommissionRate { get; set; } = 100;
}
