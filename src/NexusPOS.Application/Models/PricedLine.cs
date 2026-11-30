using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Models;

/// <summary>One basket line after promotions and member prices.</summary>
public sealed record PricedLine(BasketItem Item, decimal RegularTotal, decimal Total, string? PromotionLabel)
{
    public decimal Savings => RegularTotal - Total;
}

public sealed record BasketPricing(IReadOnlyList<PricedLine> Lines, decimal Subtotal, decimal Savings, decimal Total)
{
    public static BasketPricing Empty { get; } = new([], 0m, 0m, 0m);
}
