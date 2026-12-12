using Carentix.Domain.Common;
using Carentix.Domain.Enums;

namespace Carentix.Domain.Entities;

public class RentalVehicle : DomainRecord
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string FuelType { get; set; } = string.Empty;
    public string Transmission { get; set; } = string.Empty;
    public int Seats { get; set; }
    public decimal PricePerDay { get; set; }
    public string? ImageUrl { get; set; }
    public VehicleStatus Status { get; set; } = VehicleStatus.Available;

    public int CategoryId { get; set; }
    public VehicleCategory? Category { get; set; }
    public ICollection<RentalOrder> Bookings { get; set; } = new List<RentalOrder>();
    public ICollection<VehicleReview> Reviews { get; set; } = new List<VehicleReview>();
}
