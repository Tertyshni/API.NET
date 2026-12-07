using AutoLease.Domain.Common;
using AutoLease.Domain.Enums;
using System;

namespace AutoLease.Domain.Entities;

public class RentalContract : DomainRecord
{
    public Guid RenterProfileId { get; set; }
    public RenterProfile RenterProfile { get; set; } = null!;

    public Guid FleetVehicleId { get; set; }
    public FleetVehicle FleetVehicle { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalCost { get; set; }
    public RentalState State { get; set; } = RentalState.Pending;

    public PaymentRecord? PaymentRecord { get; set; }
}
