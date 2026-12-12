using Carentix.Domain.Common;

namespace Carentix.Domain.Entities;

public class RentalBranch : DomainRecord
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ICollection<RentalOrder> PickupBookings { get; set; } = new List<RentalOrder>();
    public ICollection<RentalOrder> ReturnBookings { get; set; } = new List<RentalOrder>();
}
