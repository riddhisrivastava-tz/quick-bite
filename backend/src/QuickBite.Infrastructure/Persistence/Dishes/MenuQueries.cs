using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Common;
using QuickBite.Application.Dishes;
using QuickBite.Domain.Dishes;

namespace QuickBite.Infrastructure.Persistence.Dishes;

public sealed class MenuQueries(QuickBiteDbContext db) : IMenuQueries
{
    public async Task<PagedResult<DishDetails>?> BrowseAsync(
        int restaurantId, MenuSearch search, CancellationToken cancellationToken)
    {
        // Without this check, an unknown restaurant would look like one with an empty menu.
        if (!await db.Restaurants.AnyAsync(r => r.Id == restaurantId, cancellationToken))
        {
            return null;
        }

        var query = db.Dishes.AsNoTracking().Where(d => d.RestaurantId == restaurantId);

        if (search.Category is not null)
        {
            query = query.Where(d => d.Category == search.Category);
        }

        if (search.MaxPrice is not null)
        {
            query = query.Where(d => d.Price <= search.MaxPrice);
        }

        if (search.AvailableOnly)
        {
            query = query.Where(d => d.IsAvailable);
        }

        if (search.VegetarianOnly)
        {
            query = query.Where(d => d.IsVegetarian);
        }

        return await Sort(query, search.SortBy, search.SortDirection)
            .Select(d => new DishDetails(d.Id, d.Name, d.Description, d.Price, d.Category, d.IsVegetarian, d.IsAvailable))
            .ToPagedResultAsync(search.Page, search.PageSize, cancellationToken);
    }

    // Id comes last so that dishes with the same name or price keep a fixed order between pages.
    private static IQueryable<Dish> Sort(IQueryable<Dish> query, DishSortBy sortBy, SortDirection direction) =>
        (sortBy, direction) switch
        {
            (DishSortBy.Price, SortDirection.Asc) => query.OrderBy(d => d.Price).ThenBy(d => d.Id),
            (DishSortBy.Price, SortDirection.Desc) => query.OrderByDescending(d => d.Price).ThenBy(d => d.Id),
            (_, SortDirection.Desc) => query.OrderByDescending(d => d.Name).ThenBy(d => d.Id),
            _ => query.OrderBy(d => d.Name).ThenBy(d => d.Id)
        };
}
