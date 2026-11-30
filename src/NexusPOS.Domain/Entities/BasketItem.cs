namespace NexusPOS.Domain.Entities;

public sealed record BasketItem(
    string Sku,
    string Name,
    decimal UnitPrice,
    int Quantity = 1,
    decimal? ExpectedWeightGrams = null,
    decimal? MemberPrice = null)
{
    public decimal LineTotal => UnitPrice * Quantity;

    public decimal? LineExpectedWeightGrams => ExpectedWeightGrams * Quantity;

    public BasketItem AddQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        return this with { Quantity = Quantity + quantity };
    }
}
