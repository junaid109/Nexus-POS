using System.Collections.ObjectModel;

namespace NexusPOS.Domain.Entities;

public sealed class Basket
{
    private readonly List<BasketItem> _items = [];

    public IReadOnlyCollection<BasketItem> Items => new ReadOnlyCollection<BasketItem>(_items);

    public int ItemCount => _items.Sum(item => item.Quantity);

    public decimal Total => _items.Sum(item => item.LineTotal);

    public decimal ExpectedWeightGrams => _items.Sum(item => item.LineExpectedWeightGrams ?? 0m);

    public void AddItem(Product product, int quantity = 1)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        var existingIndex = _items.FindIndex(item => item.Sku == product.Sku);
        if (existingIndex >= 0)
        {
            _items[existingIndex] = _items[existingIndex].AddQuantity(quantity);
            return;
        }

        _items.Add(new BasketItem(
            product.Sku,
            product.Name,
            product.UnitPrice,
            quantity,
            product.ExpectedWeightGrams,
            product.MemberPrice));
    }

    public bool RemoveItem(string sku)
    {
        var existing = _items.FirstOrDefault(item => item.Sku == sku);
        if (existing is null)
        {
            return false;
        }

        _items.Remove(existing);
        return true;
    }

    /// <summary>Takes one off a line, removing the line when it reaches zero.</summary>
    public bool DecreaseItem(string sku)
    {
        var index = _items.FindIndex(item => item.Sku == sku);
        if (index < 0)
        {
            return false;
        }

        var item = _items[index];
        if (item.Quantity <= 1)
        {
            _items.RemoveAt(index);
        }
        else
        {
            _items[index] = item with { Quantity = item.Quantity - 1 };
        }

        return true;
    }

    public void VoidBasket()
    {
        _items.Clear();
    }
}
