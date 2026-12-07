using System;
using System.Collections.Generic;
using AutoLease.Domain.Common;
using AutoLease.Domain.Enums;

namespace AutoLease.Domain.Entities;

public class FleetVehicle : DomainRecord
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ProductionYear { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal DailyRate { get; set; }
    public VehicleCategory Category { get; set; }
    public VehicleAvailability Availability { get; set; } = VehicleAvailability.Available;

    public Guid RentalLocationId { get; set; }
    public RentalLocation RentalLocation { get; set; } = null!;

    public ICollection<RentalContract> RentalContracts { get; set; }
        = new List<RentalContract>();

    public ICollection<VehiclePhoto> Photos { get; set; }
        = new List<VehiclePhoto>();
}
