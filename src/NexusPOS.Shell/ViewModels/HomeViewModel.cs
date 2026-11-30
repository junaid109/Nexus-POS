using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Application.Services;
using NexusPOS.Domain.Entities;
using NexusPOS.Shell.Interfaces;
using NexusPOS.Shell.Services;

namespace NexusPOS.Shell.ViewModels;

public enum BrowseMode
{
    Categories,
    Category,
    Search,
}

/// <summary>A category tile in "Browse categories".</summary>
public sealed record CategoryTileViewModel(string Name, string IllustrationKey, string TintHex);

/// <summary>A product tile in a category or search results.</summary>
public sealed record ProductTileViewModel(Product Product)
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    public string Name => Product.Name;

    public string IllustrationKey => Illustrations.ForProduct(Product.Name, Product.Category);

    public string TintHex => Illustrations.TintFor(Product.Category);

    public string PriceText => Product.UnitPrice.ToString("C", Uk) + (Product.IsLooseItem ? " each" : string.Empty);

    public bool HasMemberPrice => Product.MemberPrice is not null;

    public string MemberPriceText => Product.MemberPrice is { } price ? "Member " + price.ToString("C", Uk) : string.Empty;
}

/// <summary>A basket row. Updated in place so only genuinely new rows animate in.</summary>
public sealed partial class BasketLineViewModel : ObservableObject
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    public BasketLineViewModel(PricedLine line, string category)
    {
        ArgumentNullException.ThrowIfNull(line);

        Sku = line.Item.Sku;
        Name = line.Item.Name;
        IllustrationKey = Illustrations.ForProduct(line.Item.Name, category);
        TintHex = Illustrations.TintFor(category);
        Update(line);
    }

    public string Sku { get; }

    public string Name { get; }

    public string IllustrationKey { get; }

    public string TintHex { get; }

    [ObservableProperty]
    private int quantity;

    [ObservableProperty]
    private string unitPriceText = string.Empty;

    [ObservableProperty]
    private string totalText = string.Empty;

    [ObservableProperty]
    private string regularTotalText = string.Empty;

    [ObservableProperty]
    private bool hasPromotion;

    [ObservableProperty]
    private string? promotionLabel;

    /// <summary>"2 × £1.55" when more than one, otherwise empty.</summary>
    [ObservableProperty]
    private string quantityText = string.Empty;

    public void Update(PricedLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        Quantity = line.Item.Quantity;
        UnitPriceText = line.Item.UnitPrice.ToString("C", Uk);
        TotalText = line.Total.ToString("C", Uk);
        RegularTotalText = line.RegularTotal.ToString("C", Uk);
        HasPromotion = line.PromotionLabel is not null && line.Savings > 0;
        PromotionLabel = line.PromotionLabel;
        QuantityText = line.Item.Quantity > 1
            ? string.Format(Uk, "{0} × {1:C}", line.Item.Quantity, line.Item.UnitPrice)
            : string.Empty;
    }
}

/// <summary>
/// The main self-checkout screen: welcome and actions on the left, browse or search in the middle,
/// the basket on the right. Lives for the whole session.
/// </summary>
public sealed partial class HomeViewModel : ObservableObject
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");
    private const int MaxSearchLength = 24;

    private readonly CheckoutSession _session;
    private readonly INavigationService _navigationService;
    private readonly IProductCatalogService _catalog;
    private readonly IScaleSimulator _scaleSimulator;
    private readonly IReadOnlyList<Product> _demoBarcodes;
    private int _nextDemoIndex;

    public HomeViewModel(
        CheckoutSession session,
        INavigationService navigationService,
        IProductCatalogService catalog,
        IScaleSimulator scaleSimulator)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        _session = session;
        _navigationService = navigationService;
        _catalog = catalog;
        _scaleSimulator = scaleSimulator;
        _demoBarcodes = catalog.GetBarcodedItems();

        Categories = catalog.GetCategories()
            .Select(name => new CategoryTileViewModel(name, Illustrations.ForCategory(name), Illustrations.TintFor(name)))
            .ToList();

        _session.Changed += (_, _) => Refresh();
        Refresh();
    }

    /// <summary>Raised when an item is added, with its name (drives the "Added" toast).</summary>
    public event EventHandler<string>? ItemAdded;

    /// <summary>Raised whenever the total changes (drives the total "pulse").</summary>
    public event EventHandler? TotalChanged;

    public ObservableCollection<BasketLineViewModel> Lines { get; } = [];

    public IReadOnlyList<CategoryTileViewModel> Categories { get; }

    public ObservableCollection<ProductTileViewModel> Products { get; } = [];

    public IReadOnlyList<IReadOnlyList<string>> KeyboardRows { get; } =
    [
        ["Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P"],
        ["A", "S", "D", "F", "G", "H", "J", "K", "L"],
        ["Z", "X", "C", "V", "B", "N", "M"],
    ];

    // Browse / search ------------------------------------------------------------------------

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBrowsingCategories), nameof(IsInCategory), nameof(IsSearching))]
    private BrowseMode mode = BrowseMode.Categories;

    public bool IsBrowsingCategories => Mode == BrowseMode.Categories;

    public bool IsInCategory => Mode == BrowseMode.Category;

    public bool IsSearching => Mode == BrowseMode.Search;

    [ObservableProperty]
    private string selectedCategory = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSearchText))]
    private string searchText = string.Empty;

    public bool HasSearchText => SearchText.Length > 0;

    [ObservableProperty]
    private string searchSummary = "Start typing to find an item";

    // Basket ---------------------------------------------------------------------------------

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PayCommand), nameof(PayByCardCommand), nameof(AskClearBasketCommand))]
    private int itemCount;

    [ObservableProperty]
    private bool isEmpty = true;

    [ObservableProperty]
    private string subtotalText = "£0.00";

    [ObservableProperty]
    private string savingsText = "-£0.00";

    [ObservableProperty]
    private bool hasSavings;

    [ObservableProperty]
    private string totalText = "£0.00";

    [ObservableProperty]
    private bool isMember;

    [ObservableProperty]
    private string loyaltyTitle = "Loyalty Rewards";

    [ObservableProperty]
    private string loyaltyText = "Scan your card to earn points and get member prices.";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PayCommand), nameof(PayByCardCommand))]
    private bool needsAssistance;

    [ObservableProperty]
    private bool isConfirmingClear;

    [ObservableProperty]
    private string welcomeTitle = "Welcome";

    [ObservableProperty]
    private string welcomeText = "Scan an item to get started or choose an option below.";

    // Left panel actions ---------------------------------------------------------------------

    /// <summary>Demo stand-in for the barcode scanner: scans the next catalogue item.</summary>
    [RelayCommand]
    private void ScanItem()
    {
        var product = _demoBarcodes[_nextDemoIndex];
        _nextDemoIndex = (_nextDemoIndex + 1) % _demoBarcodes.Count;
        _session.Scan(product.Sku);
    }

    [RelayCommand]
    private void SearchForItem()
    {
        SearchText = string.Empty;
        UpdateSearch();
        Mode = BrowseMode.Search;
    }

    [RelayCommand]
    private void BrowseCategories() => Mode = BrowseMode.Categories;

    [RelayCommand]
    private void UseLoyaltyCard() => _navigationService.NavigateTo<LoyaltyViewModel>();

    [RelayCommand]
    private void CallForHelp() => _navigationService.NavigateTo<StaffLoginViewModel>();

    [RelayCommand]
    private void SimulateUnexpectedItem()
    {
        _scaleSimulator.UnexpectedWeightGrams += 450m;
        _session.RefreshBaggingArea();
    }

    // Middle panel ---------------------------------------------------------------------------

    [RelayCommand]
    private void OpenCategory(CategoryTileViewModel? category)
    {
        if (category is null)
        {
            return;
        }

        SelectedCategory = category.Name;
        Products.Clear();
        foreach (var product in _catalog.GetProductsInCategory(category.Name))
        {
            Products.Add(new ProductTileViewModel(product));
        }

        Mode = BrowseMode.Category;
    }

    [RelayCommand]
    private void AddProduct(ProductTileViewModel? tile)
    {
        if (tile is not null)
        {
            _session.Scan(tile.Product.Sku);
        }
    }

    [RelayCommand]
    private void PressSearchKey(string? key)
    {
        SearchText = key switch
        {
            "back" => SearchText.Length > 0 ? SearchText[..^1] : SearchText,
            "clear" => string.Empty,
            "space" when SearchText.Length is > 0 and < MaxSearchLength && !SearchText.EndsWith(' ') => SearchText + " ",
            { Length: 1 } letter when SearchText.Length < MaxSearchLength => SearchText + letter.ToLowerInvariant(),
            _ => SearchText,
        };
        UpdateSearch();
    }

    // Basket actions -------------------------------------------------------------------------

    [RelayCommand]
    private void Increase(BasketLineViewModel? line)
    {
        if (line is not null)
        {
            _session.Scan(line.Sku);
        }
    }

    [RelayCommand]
    private void Decrease(BasketLineViewModel? line)
    {
        if (line is not null)
        {
            _session.Decrease(line.Sku);
        }
    }

    [RelayCommand(CanExecute = nameof(HasItems))]
    private void AskClearBasket() => IsConfirmingClear = true;

    [RelayCommand]
    private void CancelClearBasket() => IsConfirmingClear = false;

    [RelayCommand]
    private void ConfirmClearBasket()
    {
        IsConfirmingClear = false;
        _scaleSimulator.UnexpectedWeightGrams = 0m;
        _session.VoidBasket();
    }

    [RelayCommand(CanExecute = nameof(CanPay))]
    private void Pay() => _navigationService.NavigateTo<PaymentViewModel>();

    /// <summary>Footer shortcut: go straight to the card reader.</summary>
    [RelayCommand(CanExecute = nameof(CanPay))]
    private void PayByCard() => _navigationService.NavigateTo<PaymentViewModel>().PayByCardCommand.Execute(null);

    private bool CanPay() => ItemCount > 0 && !NeedsAssistance;

    private bool HasItems() => ItemCount > 0;

    // ----------------------------------------------------------------------------------------

    private void UpdateSearch()
    {
        Products.Clear();
        if (SearchText.Trim().Length == 0)
        {
            SearchSummary = "Start typing to find an item";
            return;
        }

        var results = _catalog.Search(SearchText).Take(6).ToList();
        foreach (var product in results)
        {
            Products.Add(new ProductTileViewModel(product));
        }

        SearchSummary = results.Count switch
        {
            0 => $"No items match \"{SearchText.Trim()}\"",
            1 => "1 item found",
            _ => $"{results.Count} items found",
        };
    }

    private void Refresh()
    {
        var pricing = _session.Pricing;
        var previousTotal = TotalText;
        var previousCount = ItemCount;

        SyncLines(pricing.Lines);

        ItemCount = _session.Basket.ItemCount;
        IsEmpty = ItemCount == 0;
        SubtotalText = pricing.Subtotal.ToString("C", Uk);
        HasSavings = pricing.Savings > 0;
        SavingsText = "-" + pricing.Savings.ToString("C", Uk);
        TotalText = pricing.Total.ToString("C", Uk);
        NeedsAssistance = _session.NeedsAssistance;

        IsMember = _session.Member is not null;
        if (_session.Member is { } member)
        {
            LoyaltyTitle = $"Hi {member.FirstName} · {member.PointsBalance:N0} points";
            LoyaltyText = "Member prices are applied to your basket.";
        }
        else
        {
            LoyaltyTitle = "Loyalty Rewards";
            LoyaltyText = "Scan your card to earn points and get member prices.";
        }

        WelcomeTitle = IsEmpty ? "Welcome" : "Keep scanning";
        WelcomeText = IsEmpty
            ? "Scan an item to get started or choose an option below."
            : "Place each item in the bagging area, then scan the next one.";

        if (ItemCount > previousCount && _session.LastScannedName is { } added)
        {
            ItemAdded?.Invoke(this, added);
        }

        if (TotalText != previousTotal)
        {
            TotalChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Updates the basket rows in place (newest first) instead of rebuilding the list.</summary>
    private void SyncLines(IReadOnlyList<PricedLine> pricedLines)
    {
        var target = pricedLines.Reverse().ToList();
        var targetSkus = target.Select(line => line.Item.Sku).ToHashSet();

        for (var i = Lines.Count - 1; i >= 0; i--)
        {
            if (!targetSkus.Contains(Lines[i].Sku))
            {
                Lines.RemoveAt(i);
            }
        }

        for (var index = 0; index < target.Count; index++)
        {
            var line = target[index];
            var existing = Lines.FirstOrDefault(row => row.Sku == line.Item.Sku);
            if (existing is null)
            {
                Lines.Insert(index, new BasketLineViewModel(line, _catalog.GetProductBySku(line.Item.Sku).Category));
                continue;
            }

            existing.Update(line);
            var currentIndex = Lines.IndexOf(existing);
            if (currentIndex != index)
            {
                Lines.Move(currentIndex, index);
            }
        }
    }
}
