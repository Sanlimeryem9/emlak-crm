using EmlakCrm.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmlakCrm.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Office> Offices => Set<Office>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Neighborhood> Neighborhoods => Set<Neighborhood>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<ApartmentDetail> ApartmentDetails => Set<ApartmentDetail>();
    public DbSet<LandDetail> LandDetails => Set<LandDetail>();
    public DbSet<ShopDetail> ShopDetails => Set<ShopDetail>();
    public DbSet<CustomerRequest> CustomerRequests => Set<CustomerRequest>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<PropertyPhoto> PropertyPhotos => Set<PropertyPhoto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration class in this project (see Configurations folder).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
