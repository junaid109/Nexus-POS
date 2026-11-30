using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Application.Services;
using NexusPOS.Domain.Entities;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>A basket line as shown on screen.</summary>
public sealed record BasketLineViewModel(PricedLine Line)
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    public string Sku => Line.Item.Sku;

    public string Name => Line.Item.Name;

    public string QuantityText => Line.Item.Quantity > 1
        ? string.Format(Uk, "{0} × {1:C}", Line.Item.Quantity, Line.Item.UnitPrice)
        : string.Empty;

    public string TotalText => Line.Total.ToString("C", Uk);

    public string RegularTotalText => Line.RegularTotal.ToString("C", Uk);

    public bool HasPromotion => Line.PromotionLabel is not null && Line.Savings > 0;

    public string? PromotionLabel => Line.PromotionLabel;
}

/// <summary>A loose item (no barcode) tile on the "Look up item" panel.</summary>
public sealed record LooseItemViewModel(Product Product, string TintHex, string InkHex)
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    public string Name => Product.Name;

    public string PriceText => Product.UnitPrice.ToString("C", Uk) + " each";

    public string Initials => string.Concat(Product.Name.Split(' ').Take(2).Select(word => word[0]));

    public bool HasMemberPrice => Product.MemberPrice is not null;

    public string MemberPriceText => Product.MemberPrice is { } price ? "Member " + price.ToString("C", Uk) : string.Empty;
}

public sealed partial class ScanViewModel : ObservableObject
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    private readonly CheckoutSession _session;
    private readonly INavigationService _navigationService;
    private readonly IScaleSimulator _scaleSimulator;
    private readonly IReadOnlyList<Product> _demoBarcodes;
    private int _nextDemoIndex;

    public ScanViewModel(
        CheckoutSession session,
        INavigationService navigationService,
        IProductCatalogService catalog,
        IScaleSimulator scaleSimulator)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        _session = session;
        _navigationService = navigationService;
        _scaleSimulator = scaleSimulator;
        _demoBarcodes = catalog.GetBarcodedItems();

        LooseItems = catalog.GetLooseItems().Select(ToTile).ToList();

        _session.Changed += (_, _) => Refresh();
        Refresh();
    }

    public ObservableCollection<BasketLineViewModel> Lines { get; } = [];

    public IReadOnlyList<LooseItemViewModel> LooseItems { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PayCommand))]
    private int itemCount;

    [ObservableProperty]
    private string totalText = "£0.00";

    [ObservableProperty]
    private string savingsText = string.Empty;

    [ObservableProperty]
    private bool hasSavings;

    [ObservableProperty]
    private bool isMember;

    [ObservableProperty]
    private string memberText = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PayCommand))]
    private bool needsAssistance;

    [ObservableProperty]
    private string? lastScannedName;

    [ObservableProperty]
    private bool isEmpty = true;

    [ObservableProperty]
    private string baggingText = "Bagging area ready";

    [RelayCommand]
    private void SimulateScan()
    {
        var product = _demoBarcodes[_nextDemoIndex];
        _nextDemoIndex = (_nextDemoIndex + 1) % _demoBarcodes.Count;
        _session.Scan(product.Sku);
    }

    [RelayCommand]
    private void SimulateUnexpectedItem()
    {
        _scaleSimulator.UnexpectedWeightGrams += 450m;
        _session.RefreshBaggingArea();
    }

    [RelayCommand]
    private void AddLooseItem(LooseItemViewModel? tile)
    {
        if (tile is not null)
        {
            _session.Scan(tile.Product.Sku);
        }
    }

    [RelayCommand]
    private void RemoveLine(BasketLineViewModel? line)
    {
        if (line is not null)
        {
            _session.Remove(line.Sku);
        }
    }

    [RelayCommand(CanExecute = nameof(CanPay))]
    private void Pay() => _navigationService.NavigateTo<PaymentViewModel>();

    private bool CanPay() => ItemCount > 0 && !NeedsAssistance;

    [RelayCommand]
    private void ScanMemberCard() => _navigationService.NavigateTo<LoyaltyViewModel>();

    [RelayCommand]
    private void CallForHelp() => _navigationService.NavigateTo<StaffLoginViewModel>();

    private void Refresh()
    {
        var pricing = _session.Pricing;

        Lines.Clear();
        foreach (var line in pricing.Lines.Reverse())
        {
            Lines.Add(new BasketLineViewModel(line));
        }

        ItemCount = _session.Basket.ItemCount;
        IsEmpty = ItemCount == 0;
        TotalText = pricing.Total.ToString("C", Uk);
        HasSavings = pricing.Savings > 0;
        SavingsText = "-" + pricing.Savings.ToString("C", Uk);
        IsMember = _session.Member is not null;
        MemberText = _session.Member is { } member
            ? string.Format(Uk, "{0} · {1:N0} points", member.FirstName, member.PointsBalance)
            : string.Empty;
        NeedsAssistance = _session.NeedsAssistance;
        LastScannedName = _session.LastScannedName;
        BaggingText = NeedsAssistance ? "Unexpected item" : IsEmpty ? "Bagging area ready" : "Bagging area OK";
    }

    private static LooseItemViewModel ToTile(Product product) => product.Category switch
    {
        "Fruit" => new LooseItemViewModel(product, "#FFF1D0", "#8A5A00"),
        "Bakery" => new LooseItemViewModel(product, "#F8E6D8", "#8C3F12"),
        "Vegetables" => new LooseItemViewModel(product, "#DFF2E4", "#1F6B35"),
        _ => new LooseItemViewModel(product, "#EAF2FB", "#0B5CAD"),
    };
}
