using Carentix.Domain.Common;
using Carentix.Domain.Enums;

namespace Carentix.Domain.Entities;

public class RentalOrder : DomainRecord
{
    public int CustomerAccountId { get; set; }
    public CustomerAccount? Customer { get; set; }
    public int RentalVehicleId { get; set; }
    public RentalVehicle? Vehicle { get; set; }
    public int PickupBranchId { get; set; }
    public RentalBranch? PickupBranch { get; set; }
    public int ReturnBranchId { get; set; }
    public RentalBranch? ReturnBranch { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public PaymentRecord? Payment { get; set; }
}
