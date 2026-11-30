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
tests.AppliesMemberPriceOnlyForMembers();
tests.CheckoutSessionKeepsBasketAndIssuesReceipt();
tests.UnexpectedItemNeedsColleagueApproval();

Console.WriteLine("All NexusPOS tests passed.");

internal sealed class PricingServiceTests
{
    public void PricesKnownProductSku()
    {
        IProductCatalogService catalog = new MockProductCatalogService();
        IPricingService pricing = new PricingService(catalog);

        var product = pricing.PriceSku("50001231001");

        TestAssert.Equal("Nexus Semi Skimmed Milk 2L", product.Name);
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

    public void AppliesMemberPriceOnlyForMembers()
    {
        var catalog = new MockProductCatalogService();
        var pricing = new PricingService(catalog);
        var basket = new Basket();

        basket.AddItem(catalog.GetProductBySku("50001234004"), quantity: 2); // £2.25, member £1.75

        var regular = pricing.CalculateBasket(basket, memberPricing: false);
        var member = pricing.CalculateBasket(basket, memberPricing: true);

        TestAssert.Equal(4.50m, regular.Total);
        TestAssert.Equal(0m, regular.Savings);
        TestAssert.Equal(3.50m, member.Total);
        TestAssert.Equal(1.00m, member.Savings);
    }

    public void CheckoutSessionKeepsBasketAndIssuesReceipt()
    {
        var catalog = new MockProductCatalogService();
        var scale = new MockScaleService();
        var session = new CheckoutSession(new PricingService(catalog), scale, new WeightValidationService());

        session.Scan("50001231001");
        session.Scan("50001231001");
        session.Scan("20000000101");
        session.AttachMember(new LoyaltyMember("1234", "Alex", 100));

        TestAssert.Equal(3, session.Basket.ItemCount);
        TestAssert.Equal(2.78m, session.Pricing.Total); // 2 for £2.60 + 18p
        TestAssert.False(session.NeedsAssistance);

        var receipt = session.CompleteSale(PaymentMethod.Cash, 5.00m);

        TestAssert.Equal(2.22m, receipt.ChangeDue);
        TestAssert.Equal(2, receipt.PointsEarned);

        session.Reset();
        TestAssert.Equal(0, session.Basket.ItemCount);
        TestAssert.True(session.Member is null);
    }

    public void UnexpectedItemNeedsColleagueApproval()
    {
        var catalog = new MockProductCatalogService();
        var scale = new MockScaleService();
        var session = new CheckoutSession(new PricingService(catalog), scale, new WeightValidationService());

        session.Scan("50001235005");
        scale.UnexpectedWeightGrams = 450m;
        session.RefreshBaggingArea();
        TestAssert.True(session.NeedsAssistance);

        session.ApproveBaggingArea();
        TestAssert.False(session.NeedsAssistance);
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
