using System.ComponentModel.DataAnnotations;
using QuickBite.Api.Common;
using QuickBite.Api.Validation;
using QuickBite.Application.Common;
using QuickBite.Application.Dishes;
using QuickBite.Domain.Dishes;

namespace QuickBite.Api.Dishes;

/// <summary>Used for both adding and editing, because the same rules apply.</summary>
public sealed class DishRequest
{
    [Required, StringLength(Dish.MaxNameLength), NoNullCharacter]
    public string Name { get; init; } = "";

    [StringLength(Dish.MaxDescriptionLength), NoNullCharacter]
    public string? Description { get; init; }

    // Nullable so that leaving it out is reported as missing, not as a price of 0.
    [Required, WholePaise]
    [Range(typeof(decimal), "0.01", "10000", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal? Price { get; init; }

    [Required]
    [OneOf(nameof(DishCategory.Starter), nameof(DishCategory.MainCourse), nameof(DishCategory.Dessert), nameof(DishCategory.Beverage))]
    public string? Category { get; init; }

    /// <summary>Optional. Left out, a new dish is not vegetarian and an edited dish keeps its label.</summary>
    public bool? IsVegetarian { get; init; }

    public DishCategory ToCategory() => Enum.Parse<DishCategory>(Category!, ignoreCase: true);
}

public sealed class SetDishAvailabilityRequest
{
    // Nullable so that leaving it out is an error, instead of quietly taking the dish off sale.
    [Required]
    public bool? IsAvailable { get; init; }
}

public sealed class MenuQuery : PageQuery
{
    [OneOf(nameof(DishCategory.Starter), nameof(DishCategory.MainCourse), nameof(DishCategory.Dessert), nameof(DishCategory.Beverage))]
    public string? Category { get; init; }

    [Range(0, double.MaxValue, ErrorMessage = "{0} cannot be negative.")]
    public decimal? MaxPrice { get; init; }

    public bool AvailableOnly { get; init; }

    public bool VegetarianOnly { get; init; }

    [OneOf("name", "price")]
    public string? SortBy { get; init; }

    [OneOf("asc", "desc")]
    public string? SortDirection { get; init; }

    public MenuSearch ToSearch() => new(
        Category is null ? null : Enum.Parse<DishCategory>(Category, ignoreCase: true),
        MaxPrice,
        AvailableOnly,
        VegetarianOnly,
        SortBy is null ? DishSortBy.Name : Enum.Parse<DishSortBy>(SortBy, ignoreCase: true),
        SortDirection is null ? Application.Common.SortDirection.Asc : Enum.Parse<SortDirection>(SortDirection, ignoreCase: true),
        Page,
        PageSize);
}
