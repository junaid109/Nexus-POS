namespace NexusPOS.Application.Models;

public enum PaymentMethod
{
    Card,
    Cash,
}

public sealed record Receipt(
    Guid TransactionId,
    DateTimeOffset CompletedAt,
    IReadOnlyList<PricedLine> Lines,
    decimal Subtotal,
    decimal Savings,
    decimal Total,
    PaymentMethod PaymentMethod,
    decimal AmountTendered,
    decimal ChangeDue,
    string? CardSummary,
    string? MemberFirstName,
    int PointsEarned);
