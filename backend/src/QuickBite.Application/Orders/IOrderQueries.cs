using QuickBite.Application.Common;
using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

/// <summary>Reads orders for display. Changes nothing.</summary>
public interface IOrderQueries
{
    Task<OrderDetails?> FindAsync(int id, CancellationToken cancellationToken);

    /// <summary>One page of a customer's orders, newest first, or null if the customer does not exist.</summary>
    Task<PagedResult<OrderSummary>?> BrowseHistoryAsync(
        int customerId, OrderHistorySearch search, CancellationToken cancellationToken);
}

/// <summary>A null Status means "do not filter by this".</summary>
public sealed record OrderHistorySearch(OrderStatus? Status, int Page, int PageSize);

/// <param name="DishCount">The number of different dishes, not portions.</param>
public sealed record OrderSummary(
    int Id, int RestaurantId, string RestaurantName, int DishCount, decimal Total, OrderStatus Status, DateTimeOffset PlacedAt);

/// <summary>The last two are null unless the order was cancelled, and for orders cancelled before US-16.</summary>
public sealed record OrderDetails(
    int Id, OrderStatus Status, DateTimeOffset PlacedAt, DateTimeOffset? StatusChangedAt,
    int CustomerId, string CustomerName, int RestaurantId, string RestaurantName,
    IReadOnlyList<OrderLineDetails> Lines, decimal Subtotal, decimal DeliveryFee, decimal Total,
    string? CancellationReason, DateTimeOffset? CancelledAt);

public sealed record OrderLineDetails(int DishId, string DishName, decimal UnitPrice, int Quantity, decimal LineTotal);
