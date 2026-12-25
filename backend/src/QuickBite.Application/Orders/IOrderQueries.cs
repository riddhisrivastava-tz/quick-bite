using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

/// <summary>Reads orders for display. Changes nothing.</summary>
public interface IOrderQueries
{
    Task<OrderDetails?> FindAsync(int id, CancellationToken cancellationToken);
}

public sealed record OrderDetails(
    int Id, OrderStatus Status, DateTimeOffset PlacedAt,
    int CustomerId, string CustomerName, int RestaurantId, string RestaurantName,
    IReadOnlyList<OrderLineDetails> Lines, decimal Subtotal, decimal DeliveryFee, decimal Total);

public sealed record OrderLineDetails(int DishId, string DishName, decimal UnitPrice, int Quantity, decimal LineTotal);
