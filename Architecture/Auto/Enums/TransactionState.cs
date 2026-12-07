namespace AutoLease.Domain.Enums;

public enum TransactionState : short
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    Refunded = 3
}
