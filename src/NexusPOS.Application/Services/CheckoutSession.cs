using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Services;

/// <summary>
/// One customer's visit to the till: the basket, the loyalty member, the bagging-area state
/// and the receipt once paid. Screens read from here, so nothing is lost when navigating.
/// </summary>
public sealed class CheckoutSession
{
    private readonly IPricingService _pricingService;
    private readonly IScaleService _scaleService;
    private readonly IWeightValidationService _weightValidationService;
    private decimal _approvedOffsetGrams;

    public CheckoutSession(
        IPricingService pricingService,
        IScaleService scaleService,
        IWeightValidationService weightValidationService)
    {
        _pricingService = pricingService;
        _scaleService = scaleService;
        _weightValidationService = weightValidationService;
        Pricing = BasketPricing.Empty;
    }

    public event EventHandler? Changed;

    public Basket Basket { get; } = new();

    public LoyaltyMember? Member { get; private set; }

    public BasketPricing Pricing { get; private set; }

    public WeightValidationResult? WeightCheck { get; private set; }

    public bool NeedsAssistance => WeightCheck is { IsValid: false };

    public string? LastScannedName { get; private set; }

    public Receipt? LastReceipt { get; private set; }

    public Product Scan(string sku)
    {
        var product = _pricingService.PriceSku(sku);
        Basket.AddItem(product);
        LastScannedName = product.Name;
        Recalculate();
        return product;
    }

    public void Remove(string sku)
    {
        if (Basket.RemoveItem(sku))
        {
            LastScannedName = null;
            Recalculate();
        }
    }

    /// <summary>Takes one of an item off the basket (the "−" button).</summary>
    public void Decrease(string sku)
    {
        if (Basket.DecreaseItem(sku))
        {
            LastScannedName = null;
            Recalculate();
        }
    }

    public void AttachMember(LoyaltyMember member)
    {
        Member = member;
        Recalculate();
    }

    /// <summary>Re-reads the bagging-area scale, e.g. after something is placed or removed.</summary>
    public void RefreshBaggingArea() => Recalculate();

    /// <summary>A colleague accepts the current bagging-area weight as correct.</summary>
    public void ApproveBaggingArea()
    {
        var actual = _scaleService.ReadWeightGrams(Basket);
        _approvedOffsetGrams = actual - Basket.ExpectedWeightGrams;
        Recalculate();
    }

    public Receipt CompleteSale(PaymentMethod method, decimal amountTendered, string? cardSummary = null)
    {
        if (Basket.ItemCount == 0)
        {
            throw new InvalidOperationException("Cannot complete a sale with an empty basket.");
        }

        if (amountTendered < Pricing.Total)
        {
            throw new InvalidOperationException("Amount tendered is less than the total due.");
        }

        var receipt = new Receipt(
            Guid.CreateVersion7(),
            DateTimeOffset.Now,
            Pricing.Lines,
            Pricing.Subtotal,
            Pricing.Savings,
            Pricing.Total,
            method,
            amountTendered,
            amountTendered - Pricing.Total,
            cardSummary,
            Member?.FirstName,
            Member is null ? 0 : (int)Math.Floor(Pricing.Total));

        LastReceipt = receipt;
        return receipt;
    }

    /// <summary>Clears everything ready for the next customer.</summary>
    public void Reset()
    {
        Basket.VoidBasket();
        Member = null;
        LastScannedName = null;
        _approvedOffsetGrams = 0m;
        Recalculate();
    }

    /// <summary>Voids the basket but keeps the member (colleague action).</summary>
    public void VoidBasket()
    {
        Basket.VoidBasket();
        LastScannedName = null;
        _approvedOffsetGrams = 0m;
        Recalculate();
    }

    private void Recalculate()
    {
        Pricing = _pricingService.CalculateBasket(Basket, memberPricing: Member is not null);

        var actual = _scaleService.ReadWeightGrams(Basket) - _approvedOffsetGrams;
        WeightCheck = _weightValidationService.Validate(Basket, actual);

        Changed?.Invoke(this, EventArgs.Empty);
    }
}
