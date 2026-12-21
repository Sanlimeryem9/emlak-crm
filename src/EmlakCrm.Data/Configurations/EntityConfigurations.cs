using EmlakCrm.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmlakCrm.Data.Configurations;

public class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> b)
    {
        b.Property(x => x.Name).HasMaxLength(150);
        b.Property(x => x.Phone).HasMaxLength(30);
        b.Property(x => x.Address).HasMaxLength(300);
        b.Property(x => x.Email).HasMaxLength(150);
        b.Property(x => x.AuthorizationNumber).HasMaxLength(50);
        b.Property(x => x.DefaultSaleCommissionRate).HasPrecision(5, 2);
        b.Property(x => x.DefaultRentCommissionRate).HasPrecision(5, 2);
    }
}

public class LocationConfiguration :
    IEntityTypeConfiguration<City>,
    IEntityTypeConfiguration<District>,
    IEntityTypeConfiguration<Neighborhood>
{
    public void Configure(EntityTypeBuilder<City> b)
    {
        b.Property(x => x.Name).HasMaxLength(60);
        b.HasIndex(x => x.Name).IsUnique();
    }

    public void Configure(EntityTypeBuilder<District> b)
    {
        b.Property(x => x.Name).HasMaxLength(60);
        b.HasIndex(x => new { x.CityId, x.Name }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Neighborhood> b)
    {
        b.Property(x => x.Name).HasMaxLength(100);
        b.HasIndex(x => new { x.DistrictId, x.Name }).IsUnique();
    }
}

public class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> b)
    {
        b.Property(x => x.Address).HasMaxLength(300);
        b.Property(x => x.Block).HasMaxLength(20);
        b.Property(x => x.Parcel).HasMaxLength(20);
        // Store enums as readable text ("Heavy") instead of numbers.
        b.Property(x => x.DamageStatus).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.DamageInfoSource).HasConversion<string>().HasMaxLength(20);
        b.HasOne<Office>().WithMany().HasForeignKey(x => x.OfficeId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.OfficeId);
    }
}

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> b)
    {
        b.Property(x => x.FullName).HasMaxLength(150);
        b.Property(x => x.Phone).HasMaxLength(30);
        b.Property(x => x.Email).HasMaxLength(150);
        b.HasOne<Office>().WithMany().HasForeignKey(x => x.OfficeId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.OfficeId, x.Phone });
    }
}

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> b)
    {
        b.Property(x => x.Title).HasMaxLength(200);
        b.Property(x => x.Address).HasMaxLength(300);
        b.Property(x => x.Block).HasMaxLength(20);
        b.Property(x => x.Parcel).HasMaxLength(20);
        b.Property(x => x.ListPrice).HasPrecision(14, 2);
        b.Property(x => x.AreaM2).HasPrecision(10, 2);
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.ListingType).HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        b.HasOne<Office>().WithMany().HasForeignKey(x => x.OfficeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Building).WithMany().HasForeignKey(x => x.BuildingId).OnDelete(DeleteBehavior.SetNull);

        // One-to-one details: the detail's PropertyId is both its key and the foreign key.
        b.HasOne(x => x.ApartmentDetail).WithOne(d => d.Property).HasForeignKey<ApartmentDetail>(d => d.PropertyId);
        b.HasOne(x => x.LandDetail).WithOne(d => d.Property).HasForeignKey<LandDetail>(d => d.PropertyId);
        b.HasOne(x => x.ShopDetail).WithOne(d => d.Property).HasForeignKey<ShopDetail>(d => d.PropertyId);

        b.HasIndex(x => new { x.OfficeId, x.Status, x.ListingType, x.Type });
    }
}

public class PropertyDetailConfiguration :
    IEntityTypeConfiguration<ApartmentDetail>,
    IEntityTypeConfiguration<LandDetail>,
    IEntityTypeConfiguration<ShopDetail>
{
    public void Configure(EntityTypeBuilder<ApartmentDetail> b)
    {
        b.HasKey(x => x.PropertyId);
        b.Property(x => x.Heating).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.MonthlyDues).HasPrecision(10, 2);
    }

    public void Configure(EntityTypeBuilder<LandDetail> b)
    {
        b.HasKey(x => x.PropertyId);
        b.Property(x => x.ZoningStatus).HasMaxLength(100);
        b.Property(x => x.FloorAreaRatio).HasPrecision(5, 2);
        b.Property(x => x.RoadFrontageM).HasPrecision(8, 2);
    }

    public void Configure(EntityTypeBuilder<ShopDetail> b)
    {
        b.HasKey(x => x.PropertyId);
        b.Property(x => x.FrontageM).HasPrecision(8, 2);
        b.Property(x => x.CeilingHeightM).HasPrecision(5, 2);
        b.Property(x => x.CurrentMonthlyRent).HasPrecision(12, 2);
    }
}

public class CustomerRequestConfiguration : IEntityTypeConfiguration<CustomerRequest>
{
    public void Configure(EntityTypeBuilder<CustomerRequest> b)
    {
        b.Property(x => x.ListingType).HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.PropertyType).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.MinPrice).HasPrecision(14, 2);
        b.Property(x => x.MaxPrice).HasPrecision(14, 2);
        b.Property(x => x.MinAreaM2).HasPrecision(10, 2);
        b.HasOne(x => x.Person).WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.District).WithMany().HasForeignKey(x => x.DistrictId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Office>().WithMany().HasForeignKey(x => x.OfficeId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.OfficeId, x.IsOpen });
    }
}

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> b)
    {
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Feedback).HasConversion<string>().HasMaxLength(20);
        b.HasOne(x => x.Property).WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Person).WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CustomerRequest).WithMany().HasForeignKey(x => x.CustomerRequestId).OnDelete(DeleteBehavior.SetNull);
        b.HasOne<Office>().WithMany().HasForeignKey(x => x.OfficeId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.OfficeId, x.StartsAt });
    }
}

public class PropertyPhotoConfiguration : IEntityTypeConfiguration<PropertyPhoto>
{
    public void Configure(EntityTypeBuilder<PropertyPhoto> b)
    {
        b.Property(x => x.FileName).HasMaxLength(100);
        b.Property(x => x.ContentType).HasMaxLength(50);
        b.HasOne(x => x.Property).WithMany(p => p.Photos).HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.PropertyId, x.SortOrder });
    }
}
