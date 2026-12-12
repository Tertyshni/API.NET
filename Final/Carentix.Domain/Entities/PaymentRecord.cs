using Carentix.Domain.Common;

namespace Carentix.Domain.Entities;

public class PaymentRecord : DomainRecord
{
    public int RentalOrderId { get; set; }
    public RentalOrder? Booking { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string? TransactionReference { get; set; }
}
