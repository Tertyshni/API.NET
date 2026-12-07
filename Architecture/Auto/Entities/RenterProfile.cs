using AutoLease.Domain.Common;
using AutoLease.Domain.Enums;
using System;
using System.Collections.Generic;

namespace AutoLease.Domain.Entities;

public class RenterProfile : DomainRecord
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PasswordSalt { get; set; }
    public AccountRole Role { get; set; } = AccountRole.User;

    public bool IsEmailConfirmed { get; set; }
    public string? EmailConfirmationCode { get; set; }
    public DateTime? EmailConfirmationExpiresAt { get; set; }

    public ICollection<RentalContract> RentalContracts { get; set; }
        = new List<RentalContract>();
}
