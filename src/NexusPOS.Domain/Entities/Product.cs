namespace NexusPOS.Domain.Entities;

/// <summary>A sellable product as known to the till's catalogue.</summary>
/// <param name="Sku">Barcode / stock keeping unit.</param>
/// <param name="Name">Display name shown on screen and receipt.</param>
/// <param name="UnitPrice">Regular shelf price.</param>
/// <param name="ExpectedWeightGrams">Weight used by the bagging-area check.</param>
/// <param name="MemberPrice">Lower price for loyalty members, if any.</param>
/// <param name="Category">Catalogue category, used by "Look up item".</param>
/// <param name="IsLooseItem">True for items without a barcode that are picked from "Look up item".</param>
public sealed record Product(
    string Sku,
    string Name,
    decimal UnitPrice,
    decimal? ExpectedWeightGrams = null,
    decimal? MemberPrice = null,
    string Category = "Groceries",
    bool IsLooseItem = false);
