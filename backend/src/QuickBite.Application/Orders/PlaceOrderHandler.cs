using Microsoft.Extensions.Logging;
using QuickBite.Application.Common;
using QuickBite.Application.Customers;
using QuickBite.Application.Dishes;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

/// <summary>US-10: a customer places an order. Loads what is needed; the rules themselves are in <see cref="Order"/>.</summary>
public sealed class PlaceOrderHandler(
    ICustomerRepository customers, IRestaurantRepository restaurants, IDishRepository dishes, IOrderRepository orders,
    IUnitOfWork unitOfWork, DeliveryFeePolicy delivery, TimeProvider clock, ILogger<PlaceOrderHandler> logger)
{
    /// <returns>The new order's number.</returns>
    public async Task<int> HandleAsync(
        int customerId, int restaurantId, IReadOnlyCollection<OrderItem> items, CancellationToken cancellationToken)
    {
        if (!await customers.ExistsAsync(customerId, cancellationToken))
        {
            throw CustomerErrors.NotFound(customerId);
        }

        var restaurant = await restaurants.FindAsync(restaurantId, cancellationToken)
            ?? throw RestaurantErrors.NotFound(restaurantId);
        var orderedDishes = await dishes.FindManyAsync([.. items.Select(item => item.DishId)], cancellationToken);

        var order = Order.Place(customerId, restaurant, items, orderedDishes, delivery, clock.GetUtcNowForStorage());

        // The order and its lines are saved together, or not at all.
        orders.Add(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Order {OrderId} placed by customer {CustomerId} with restaurant {RestaurantId}, total {Total}",
            order.Id, customerId, restaurantId, order.Total);
        return order.Id;
    }
}
