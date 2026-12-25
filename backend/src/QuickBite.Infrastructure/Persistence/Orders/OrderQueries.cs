using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Common;
using QuickBite.Application.Orders;

namespace QuickBite.Infrastructure.Persistence.Orders;

public sealed class OrderQueries(QuickBiteDbContext db) : IOrderQueries
{
    /// <summary>One database query for everything, however many dishes the order has.</summary>
    public Task<OrderDetails?> FindAsync(int id, CancellationToken cancellationToken) =>
        (from order in db.Orders.AsNoTracking()
         join customer in db.Customers on order.CustomerId equals customer.Id
         join restaurant in db.Restaurants on order.RestaurantId equals restaurant.Id
         where order.Id == id
         select new OrderDetails(
             order.Id, order.Status, order.PlacedAt, order.StatusChangedAt,
             customer.Id, customer.FullName, restaurant.Id, restaurant.Name,
             order.Lines
                 .OrderBy(line => line.Id)
                 .Select(line => new OrderLineDetails(
                     line.DishId, line.DishName, line.UnitPrice, line.Quantity, line.LineTotal))
                 .ToList(),
             order.Subtotal, order.DeliveryFee, order.Total,
             order.CancellationReason, order.CancelledAt))
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<PagedResult<OrderSummary>?> BrowseHistoryAsync(
        int customerId, OrderHistorySearch search, CancellationToken cancellationToken)
    {
        // Without this check, an unknown customer would look like one who has not ordered yet.
        if (!await db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
        {
            return null;
        }

        var orders = db.Orders.AsNoTracking().Where(o => o.CustomerId == customerId);

        if (search.Status is not null)
        {
            orders = orders.Where(o => o.Status == search.Status);
        }

        return await (
            from order in orders
            join restaurant in db.Restaurants on order.RestaurantId equals restaurant.Id
            orderby order.PlacedAt descending, order.Id descending
            select new OrderSummary(
                order.Id, restaurant.Id, restaurant.Name, order.Lines.Count, order.Total, order.Status, order.PlacedAt))
            .ToPagedResultAsync(search.Page, search.PageSize, cancellationToken);
    }
}
