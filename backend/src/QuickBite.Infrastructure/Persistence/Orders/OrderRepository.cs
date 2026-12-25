using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Orders;
using QuickBite.Domain.Orders;

namespace QuickBite.Infrastructure.Persistence.Orders;

public sealed class OrderRepository(QuickBiteDbContext db) : IOrderRepository
{
    public Task<Order?> FindAsync(int id, CancellationToken cancellationToken) =>
        db.Orders.FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public void Add(Order order) => db.Orders.Add(order);
}
