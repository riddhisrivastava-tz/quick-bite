using QuickBite.Domain.Common;

namespace QuickBite.Domain.Dishes;

/// <summary>One dish on one restaurant's menu. Dishes are never deleted, only made unavailable.</summary>
public sealed class Dish
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;
    public const decimal MaxPrice = 10_000m;

    private Dish(int restaurantId, string name, string? description, decimal price, DishCategory category, bool isVegetarian)
    {
        RestaurantId = restaurantId;
        Name = name;
        Description = description;
        Price = price;
        Category = category;
        IsVegetarian = isVegetarian;
        IsAvailable = true;
    }

    /// <summary>Given by the database when the dish is first saved.</summary>
    public int Id { get; private set; }

    /// <summary>A dish stays with the same restaurant for good.</summary>
    public int RestaurantId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    /// <summary>In rupees, with at most 2 decimal places.</summary>
    public decimal Price { get; private set; }

    public DishCategory Category { get; private set; }

    public bool IsVegetarian { get; private set; }

    /// <summary>Whether the dish can be added to a new order.</summary>
    public bool IsAvailable { get; private set; }

    /// <summary>Adds a dish to a menu. It can be ordered straight away.</summary>
    public static Dish Create(
        int restaurantId, string name, string? description, decimal price, DishCategory category, bool isVegetarian) =>
        new(restaurantId, CheckName(name), CheckDescription(description), CheckPrice(price), category, isVegetarian);

    /// <summary>Replaces the dish's details. Availability is changed separately.</summary>
    public void Edit(string name, string? description, decimal price, DishCategory category, bool isVegetarian)
    {
        // Check everything first, so a refused edit changes nothing.
        var (newName, newDescription, newPrice) = (CheckName(name), CheckDescription(description), CheckPrice(price));

        Name = newName;
        Description = newDescription;
        Price = newPrice;
        Category = category;
        IsVegetarian = isVegetarian;
    }

    public void MakeAvailable() => IsAvailable = true;

    public void MakeUnavailable() => IsAvailable = false;

    private static string CheckName(string name) => Guard.RequireText(name, MaxNameLength, nameof(name));

    private static string? CheckDescription(string? description) =>
        string.IsNullOrWhiteSpace(description)
            ? null
            : Guard.RequireText(description, MaxDescriptionLength, nameof(description));

    private static decimal CheckPrice(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(price, MaxPrice);
        ArgumentOutOfRangeException.ThrowIfNotEqual(price, decimal.Round(price, 2));
        return price;
    }
}
