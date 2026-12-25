using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Common;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Infrastructure.Persistence.Restaurants;

public sealed class RestaurantQueries(QuickBiteDbContext db) : IRestaurantQueries
{
    public Task<PagedResult<RestaurantSummary>> SearchAsync(RestaurantSearch search, CancellationToken cancellationToken)
    {
        var query = db.Restaurants.AsNoTracking();

        if (search.City is not null)
        {
            var city = search.City.ToLowerInvariant();
            query = query.Where(r => r.City.ToLower() == city);
        }

        if (search.IsOpen is not null)
        {
            query = query.Where(r => r.IsOpen == search.IsOpen);
        }

        return Sort(query, search.SortBy, search.SortDirection)
            .Select(r => new RestaurantSummary(r.Id, r.Name, r.City, r.IsOpen, r.JoinedAt))
            .ToPagedResultAsync(search.Page, search.PageSize, cancellationToken);
    }

    public Task<RestaurantDetails?> FindAsync(int id, CancellationToken cancellationToken) =>
        db.Restaurants.AsNoTracking()
            .Where(r => r.Id == id)
            // The database counts the dishes, in the same query.
            .Select(r => new RestaurantDetails(
                r.Id, r.Name, r.City, r.IsOpen, r.JoinedAt,
                db.Dishes.Count(d => d.RestaurantId == r.Id && d.IsAvailable)))
            .FirstOrDefaultAsync(cancellationToken);

    // Id comes last so that restaurants with the same name keep a fixed order between pages.
    private static IQueryable<Restaurant> Sort(
        IQueryable<Restaurant> query, RestaurantSortBy sortBy, SortDirection direction) =>
        (sortBy, direction) switch
        {
            (RestaurantSortBy.JoinedAt, SortDirection.Asc) => query.OrderBy(r => r.JoinedAt).ThenBy(r => r.Id),
            (RestaurantSortBy.JoinedAt, SortDirection.Desc) => query.OrderByDescending(r => r.JoinedAt).ThenBy(r => r.Id),
            (_, SortDirection.Desc) => query.OrderByDescending(r => r.Name).ThenBy(r => r.Id),
            _ => query.OrderBy(r => r.Name).ThenBy(r => r.Id)
        };
}
