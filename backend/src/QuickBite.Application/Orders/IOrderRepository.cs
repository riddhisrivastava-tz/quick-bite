using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

public interface IOrderRepository
{
    /// <summary>Finds an order to change its status. Its lines are not loaded.</summary>
    Task<Order?> FindAsync(int id, CancellationToken cancellationToken);

    void Add(Order order);
}
