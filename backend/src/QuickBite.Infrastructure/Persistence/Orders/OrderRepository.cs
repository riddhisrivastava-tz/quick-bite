using QuickBite.Application.Orders;
using QuickBite.Domain.Orders;

namespace QuickBite.Infrastructure.Persistence.Orders;

public sealed class OrderRepository(QuickBiteDbContext db) : IOrderRepository
{
    public void Add(Order order) => db.Orders.Add(order);
}
