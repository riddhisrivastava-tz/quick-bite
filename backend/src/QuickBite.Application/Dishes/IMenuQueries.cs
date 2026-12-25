using QuickBite.Application.Common;
using QuickBite.Domain.Dishes;

namespace QuickBite.Application.Dishes;

/// <summary>Reads menus for display. Changes nothing.</summary>
public interface IMenuQueries
{
    /// <summary>One page of a restaurant's menu, or null if the restaurant does not exist.</summary>
    Task<PagedResult<DishDetails>?> BrowseAsync(int restaurantId, MenuSearch search, CancellationToken cancellationToken);
}

public enum DishSortBy
{
    Name,
    Price
}

/// <summary>A null Category or MaxPrice means "do not filter by this".</summary>
public sealed record MenuSearch(
    DishCategory? Category, decimal? MaxPrice, bool AvailableOnly, bool VegetarianOnly,
    DishSortBy SortBy, SortDirection SortDirection, int Page, int PageSize);

public sealed record DishDetails(
    int Id, string Name, string? Description, decimal Price, DishCategory Category, bool IsVegetarian, bool IsAvailable);
