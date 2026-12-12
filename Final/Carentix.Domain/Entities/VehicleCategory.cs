using Carentix.Domain.Common;

namespace Carentix.Domain.Entities;

public class VehicleCategory : DomainRecord
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<RentalVehicle> Cars { get; set; } = new List<RentalVehicle>();
}
