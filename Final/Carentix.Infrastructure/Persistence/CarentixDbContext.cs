using Carentix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Carentix.Infrastructure.Persistence;

public sealed class CarentixDbContext(DbContextOptions<CarentixDbContext> options) : DbContext(options)
{
    public DbSet<CustomerAccount> Users => Set<CustomerAccount>();
    public DbSet<RentalVehicle> Cars => Set<RentalVehicle>();
    public DbSet<VehicleCategory> Categories => Set<VehicleCategory>();
    public DbSet<RentalOrder> Bookings => Set<RentalOrder>();
    public DbSet<PaymentRecord> Payments => Set<PaymentRecord>();
    public DbSet<VehicleReview> Reviews => Set<VehicleReview>();
    public DbSet<RentalBranch> Locations => Set<RentalBranch>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CustomerAccount>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<CustomerAccount>().Property(x => x.Email).HasMaxLength(256);
        builder.Entity<CustomerAccount>().Property(x => x.FullName).HasMaxLength(120);

        builder.Entity<VehicleCategory>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<VehicleCategory>().HasData(
            new VehicleCategory { Id = 1, Name = "Economy", Description = "Compact and economical cars", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new VehicleCategory { Id = 2, Name = "Comfort", Description = "Comfortable everyday cars", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new VehicleCategory { Id = 3, Name = "SUV", Description = "Sport utility vehicles", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new VehicleCategory { Id = 4, Name = "Premium", Description = "Premium class vehicles", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });

        builder.Entity<RentalBranch>().HasData(
            new RentalBranch { Id = 1, Name = "Central Branch", Address = "1 Central Street", City = "Odesa", Phone = "+380000000001", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RentalBranch { Id = 2, Name = "Airport Branch", Address = "1 Airport Road", City = "Odesa", Phone = "+380000000002", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });

        builder.Entity<RentalVehicle>().HasIndex(x => x.RegistrationNumber).IsUnique();
        builder.Entity<RentalVehicle>().Property(x => x.PricePerDay).HasPrecision(10, 2);
        builder.Entity<RentalVehicle>().HasData(
            new RentalVehicle { Id = 1, Brand = "Toyota", Model = "Corolla", Year = 2022, RegistrationNumber = "AA0001AA", FuelType = "Petrol", Transmission = "Automatic", Seats = 5, PricePerDay = 45m, Status = Carentix.Domain.Enums.VehicleStatus.Available, CategoryId = 2, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RentalVehicle { Id = 2, Brand = "Volkswagen", Model = "Golf", Year = 2021, RegistrationNumber = "AA0002AA", FuelType = "Diesel", Transmission = "Manual", Seats = 5, PricePerDay = 38m, Status = Carentix.Domain.Enums.VehicleStatus.Available, CategoryId = 1, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RentalVehicle { Id = 3, Brand = "Toyota", Model = "RAV4", Year = 2023, RegistrationNumber = "AA0003AA", FuelType = "Hybrid", Transmission = "Automatic", Seats = 5, PricePerDay = 68m, Status = Carentix.Domain.Enums.VehicleStatus.Available, CategoryId = 3, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RentalVehicle { Id = 4, Brand = "BMW", Model = "3 Series", Year = 2022, RegistrationNumber = "AA0004AA", FuelType = "Petrol", Transmission = "Automatic", Seats = 5, PricePerDay = 85m, Status = Carentix.Domain.Enums.VehicleStatus.Available, CategoryId = 4, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });

        builder.Entity<RentalVehicle>().HasOne(x => x.Category).WithMany(x => x.Cars).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalOrder>().Property(x => x.TotalPrice).HasPrecision(10, 2);
        builder.Entity<RentalOrder>().HasOne(x => x.PickupBranch).WithMany(x => x.PickupBookings).HasForeignKey(x => x.PickupBranchId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalOrder>().HasOne(x => x.ReturnBranch).WithMany(x => x.ReturnBookings).HasForeignKey(x => x.ReturnBranchId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PaymentRecord>().Property(x => x.Amount).HasPrecision(10, 2);
        builder.Entity<PaymentRecord>().HasIndex(x => x.RentalOrderId).IsUnique();
        builder.Entity<VehicleReview>().HasOne(x => x.Customer).WithMany(x => x.Reviews).HasForeignKey(x => x.CustomerAccountId).OnDelete(DeleteBehavior.Restrict);
    }
}
