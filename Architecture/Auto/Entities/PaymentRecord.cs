using AutoLease.Domain.Common;
using System;
using AutoLease.Domain.Enums;

namespace AutoLease.Domain.Entities;

public class PaymentRecord : DomainRecord
{
    public Guid RentalContractId { get; set; }
    public RentalContract RentalContract { get; set; } = null!;

    public decimal Amount { get; set; }
    public TransactionState State { get; set; } = TransactionState.Pending;
    public TransactionMethod Method { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? ExternalTransactionId { get; set; }
}
