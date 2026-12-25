using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

/// <summary>The answer after an order's status changes.</summary>
public sealed record OrderStatusDetails(int Id, OrderStatus Status, DateTimeOffset? StatusChangedAt)
{
    public static OrderStatusDetails Of(Order order) => new(order.Id, order.Status, order.StatusChangedAt);
}
