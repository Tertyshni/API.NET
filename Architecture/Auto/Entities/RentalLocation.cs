using AutoLease.Domain.Common;
using System.Collections.Generic;

namespace AutoLease.Domain.Entities;

public class RentalLocation : DomainRecord
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public ICollection<FleetVehicle> FleetVehicles { get; set; }
        = new List<FleetVehicle>();
}
