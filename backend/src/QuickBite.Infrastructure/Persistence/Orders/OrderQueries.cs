using Microsoft.EntityFrameworkCore;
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
             order.Id, order.Status, order.PlacedAt,
             customer.Id, customer.FullName, restaurant.Id, restaurant.Name,
             order.Lines
                 .OrderBy(line => line.Id)
                 .Select(line => new OrderLineDetails(
                     line.DishId, line.DishName, line.UnitPrice, line.Quantity, line.LineTotal))
                 .ToList(),
             order.Subtotal, order.DeliveryFee, order.Total))
        .FirstOrDefaultAsync(cancellationToken);
}
