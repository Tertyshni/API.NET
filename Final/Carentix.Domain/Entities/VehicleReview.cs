using Carentix.Domain.Common;

namespace Carentix.Domain.Entities;

public class VehicleReview : DomainRecord
{
    public int CustomerAccountId { get; set; }
    public CustomerAccount? Customer { get; set; }
    public int RentalVehicleId { get; set; }
    public RentalVehicle? Vehicle { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}
