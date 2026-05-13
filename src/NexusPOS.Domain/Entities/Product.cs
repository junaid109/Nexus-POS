namespace NexusPOS.Domain.Entities;

public sealed record Product(
    string Sku,
    string Name,
    decimal UnitPrice,
    decimal? ExpectedWeightGrams = null);
