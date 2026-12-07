using AutoLease.Domain.Common;
using System;

namespace AutoLease.Domain.Entities;

public class VehiclePhoto : DomainRecord
{
    public Guid FleetVehicleId { get; set; }
    public FleetVehicle FleetVehicle { get; set; } = null!;

    public string ImageUrl { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
