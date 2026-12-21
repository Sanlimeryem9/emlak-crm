using EmlakCrm.Domain.Entities;

namespace EmlakCrm.Web.Models;

public class DashboardViewModel
{
    public int ActiveListings { get; set; }
    public int ForSale { get; set; }
    public int ForRent { get; set; }
    public int People { get; set; }
    public int OpenRequests { get; set; }
    public List<Property> Latest { get; set; } = new();
    public List<Appointment> Upcoming { get; set; } = new();
}
