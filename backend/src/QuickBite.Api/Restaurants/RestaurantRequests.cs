using System.ComponentModel.DataAnnotations;
using QuickBite.Api.Common;
using QuickBite.Api.Validation;
using QuickBite.Application.Common;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Api.Restaurants;

public sealed class OnboardRestaurantRequest
{
    [Required, StringLength(Restaurant.MaxNameLength), NoNullCharacter]
    public string Name { get; init; } = "";

    [Required, StringLength(Restaurant.MaxCityLength), NoNullCharacter]
    public string City { get; init; } = "";
}

public sealed class SetRestaurantOpenRequest
{
    // Nullable so that leaving it out is an error, instead of quietly closing the restaurant.
    [Required]
    public bool? IsOpen { get; init; }
}

public sealed class RestaurantListQuery : PageQuery
{
    [NoNullCharacter]
    public string? City { get; init; }

    public bool? IsOpen { get; init; }

    [OneOf("name", "joinedAt")]
    public string? SortBy { get; init; }

    [OneOf("asc", "desc")]
    public string? SortDirection { get; init; }

    public RestaurantSearch ToSearch() => new(
        string.IsNullOrWhiteSpace(City) ? null : City.Trim(),
        IsOpen,
        SortBy is null ? RestaurantSortBy.Name : Enum.Parse<RestaurantSortBy>(SortBy, ignoreCase: true),
        SortDirection is null ? Application.Common.SortDirection.Asc : Enum.Parse<SortDirection>(SortDirection, ignoreCase: true),
        Page,
        PageSize);
}
