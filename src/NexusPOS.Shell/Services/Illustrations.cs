namespace NexusPOS.Shell.Services;

/// <summary>Picks the illustration and tile tint for a product or category.</summary>
public static class Illustrations
{
    private static readonly (string Keyword, string Key)[] ByName =
    [
        ("banana", "Illus.Banana"),
        ("apple", "Illus.Apple"),
        ("lemon", "Illus.Lemon"),
        ("avocado", "Illus.Avocado"),
        ("pepper", "Illus.Pepper"),
        ("broccoli", "Illus.Veg"),
        ("croissant", "Illus.Croissant"),
        ("roll", "Illus.Bread"),
        ("bread", "Illus.Bread"),
        ("loaf", "Illus.Bread"),
        ("coffee", "Illus.Coffee"),
        ("milk chocolate", "Illus.Snacks"),
        ("milk", "Illus.Milk"),
        ("yoghurt", "Illus.Milk"),
        ("eggs", "Illus.Eggs"),
        ("cheddar", "Illus.Cheese"),
    ];

    public static string ForProduct(string name, string category)
    {
        ArgumentNullException.ThrowIfNull(name);

        foreach (var (keyword, key) in ByName)
        {
            if (name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                return key;
            }
        }

        return ForCategory(category);
    }

    public static string ForCategory(string category) => category switch
    {
        "Fresh Food" => "Illus.Apple",
        "Bakery" => "Illus.Croissant",
        "Drinks" => "Illus.Drinks",
        "Snacks" => "Illus.Snacks",
        "Dairy & Eggs" => "Illus.Milk",
        "Frozen" => "Illus.Frozen",
        "Household" => "Illus.Household",
        "Health & Beauty" => "Illus.Beauty",
        _ => "Illus.Box",
    };

    /// <summary>Soft background tint behind a category's illustration.</summary>
    public static string TintFor(string category) => category switch
    {
        "Fresh Food" => "#FDEEEE",
        "Bakery" => "#FCF1E4",
        "Drinks" => "#EAF3FC",
        "Snacks" => "#FFF5DA",
        "Dairy & Eggs" => "#EEF2F7",
        "Frozen" => "#E8F4FB",
        "Household" => "#E5F5F2",
        "Health & Beauty" => "#FBEEF4",
        _ => "#F2EFEA",
    };
}
