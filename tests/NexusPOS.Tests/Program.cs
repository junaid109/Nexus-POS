using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Application.Services;
using NexusPOS.Domain.Entities;
using NexusPOS.Infrastructure.Services;

var tests = new PricingServiceTests();
tests.PricesKnownProductSku();
tests.AppliesTwoForPromotionToEligibleBasketLine();
tests.AcceptsBasketWeightWithinTolerance();
tests.RejectsBasketWeightOutsideTolerance();

Console.WriteLine("All NexusPOS tests passed.");

internal sealed class PricingServiceTests
{
    public void PricesKnownProductSku()
    {
        IProductCatalogService catalog = new MockProductCatalogService();
        IPricingService pricing = new PricingService(catalog);

        var product = pricing.PriceSku("50001231001");

        TestAssert.Equal("Tesco Semi Skimmed Milk 2L", product.Name);
        TestAssert.Equal(1.55m, product.UnitPrice);
    }

    public void AppliesTwoForPromotionToEligibleBasketLine()
    {
        IProductCatalogService catalog = new MockProductCatalogService();
        IPricingService pricing = new PricingService(catalog);
        var basket = new Basket();

        basket.AddItem(catalog.GetProductBySku("50001231001"), quantity: 2);

        var total = pricing.CalculateBasketTotal(basket);

        TestAssert.Equal(2.60m, total);
    }

    public void AcceptsBasketWeightWithinTolerance()
    {
        IProductCatalogService catalog = new MockProductCatalogService();
        IWeightValidationService validator = new WeightValidationService();
        var basket = new Basket();

        basket.AddItem(catalog.GetProductBySku("50001231001"));

        var result = validator.Validate(basket, actualWeightGrams: 2_075m);

        TestAssert.True(result.IsValid);
        TestAssert.Equal(2_060m, result.ExpectedWeightGrams);
    }

    public void RejectsBasketWeightOutsideTolerance()
    {
        IProductCatalogService catalog = new MockProductCatalogService();
        IWeightValidationService validator = new WeightValidationService();
        var basket = new Basket();

        basket.AddItem(catalog.GetProductBySku("50001231001"));

        var result = validator.Validate(basket, actualWeightGrams: 2_300m);

        TestAssert.False(result.IsValid);
        TestAssert.Equal(240m, result.DifferenceGrams);
    }
}

internal static class TestAssert
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected {expected}, got {actual}.");
        }
    }

    public static void True(bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("Expected condition to be true.");
        }
    }

    public static void False(bool condition)
    {
        if (condition)
        {
            throw new InvalidOperationException("Expected condition to be false.");
        }
    }
}
