using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

public interface IOrderRepository
{
    void Add(Order order);
}
