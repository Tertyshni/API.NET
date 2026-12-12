using Carentix.Domain.Common;
using Carentix.Domain.Enums;

namespace Carentix.Domain.Entities;

public class CustomerAccount : DomainRecord
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;

    public bool EmailConfirmed { get; set; }
    public string? EmailConfirmationToken { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetExpiresAt { get; set; }

    public ICollection<RentalOrder> Bookings { get; set; } = new List<RentalOrder>();
    public ICollection<VehicleReview> Reviews { get; set; } = new List<VehicleReview>();
}
