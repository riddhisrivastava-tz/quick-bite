using QuickBite.Application.Common;

namespace QuickBite.Application.Restaurants;

/// <summary>Reads restaurants for display. Changes nothing.</summary>
public interface IRestaurantQueries
{
    Task<PagedResult<RestaurantSummary>> SearchAsync(RestaurantSearch search, CancellationToken cancellationToken);

    Task<RestaurantDetails?> FindAsync(int id, CancellationToken cancellationToken);
}

public enum RestaurantSortBy
{
    Name,
    JoinedAt
}

/// <summary>A null City or IsOpen means "do not filter by this".</summary>
public sealed record RestaurantSearch(
    string? City, bool? IsOpen, RestaurantSortBy SortBy, SortDirection SortDirection, int Page, int PageSize);

public sealed record RestaurantSummary(int Id, string Name, string City, bool IsOpen, DateTimeOffset JoinedAt);

public sealed record RestaurantDetails(
    int Id, string Name, string City, bool IsOpen, DateTimeOffset JoinedAt, int AvailableDishCount);
