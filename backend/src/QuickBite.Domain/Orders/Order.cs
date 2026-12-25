using QuickBite.Domain.Common;
using QuickBite.Domain.Dishes;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Domain.Orders;

/// <summary>What the customer asked for: a dish and how many.</summary>
public sealed record OrderItem(int DishId, int Quantity);

/// <summary>An order is a financial record. Nothing about what was charged can change after it is placed.</summary>
public sealed class Order
{
    public const int MaxDishes = 20;
    public const int MaxQuantity = 10;
    public const int MaxCancellationReasonLength = 250;

    private readonly List<OrderLine> _lines = [];

    private Order(int customerId, int restaurantId, DateTimeOffset placedAt)
    {
        CustomerId = customerId;
        RestaurantId = restaurantId;
        PlacedAt = placedAt;
        Status = OrderStatus.Placed;
    }

    /// <summary>The order number, given by the database when the order is first saved.</summary>
    public int Id { get; private set; }

    public int CustomerId { get; private set; }

    public int RestaurantId { get; private set; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyList<OrderLine> Lines => _lines;

    /// <summary>The cost of the dishes, before delivery.</summary>
    public decimal Subtotal { get; private set; }

    public decimal DeliveryFee { get; private set; }

    public decimal Total { get; private set; }

    public DateTimeOffset PlacedAt { get; private set; }

    /// <summary>When the status last changed, or null while the order is still as it was placed.</summary>
    public DateTimeOffset? StatusChangedAt { get; private set; }

    /// <summary>Why the customer cancelled. Also null for orders cancelled before a reason was asked for.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>Set together with the reason, so it is null in the same cases.</summary>
    public DateTimeOffset? CancelledAt { get; private set; }

    /// <summary>Checks the order, copies each dish's name and price, and works out what to charge.</summary>
    /// <param name="dishes">The dishes that were found for the items. One that is missing does not exist.</param>
    /// <exception cref="BusinessRuleException">The restaurant is closed, or some dishes cannot be ordered.</exception>
    public static Order Place(
        int customerId, Restaurant restaurant, IReadOnlyCollection<OrderItem> items, IEnumerable<Dish> dishes,
        DeliveryFeePolicy delivery, DateTimeOffset placedAt)
    {
        RequireValidItems(items);

        if (!restaurant.IsOpen)
        {
            throw new BusinessRuleException($"{restaurant.Name} is closed and is not taking orders right now.");
        }

        var dishesById = dishes.ToDictionary(dish => dish.Id);
        RequireOrderable(items, dishesById, restaurant.Id);

        var order = new Order(customerId, restaurant.Id, placedAt);
        order._lines.AddRange(items.Select(item => OrderLine.For(dishesById[item.DishId], item.Quantity)));
        order.Subtotal = order._lines.Sum(line => line.LineTotal);
        order.DeliveryFee = delivery.FeeFor(order.Subtotal);
        order.Total = order.Subtotal + order.DeliveryFee;
        return order;
    }

    /// <summary>Moves the order one step: Placed, Preparing, OutForDelivery, Delivered.</summary>
    /// <exception cref="ConflictException">That is not the next step, or the order is finished.</exception>
    public void MoveTo(OrderStatus next, DateTimeOffset changedAt)
    {
        // The API sends cancellations to Cancel. Arriving here means that check was missed, which is a bug.
        if (next == OrderStatus.Cancelled)
        {
            throw new ArgumentException($"Use {nameof(Cancel)} to cancel an order.", nameof(next));
        }

        OrderStatus? allowed = Status switch
        {
            OrderStatus.Placed => OrderStatus.Preparing,
            OrderStatus.Preparing => OrderStatus.OutForDelivery,
            OrderStatus.OutForDelivery => OrderStatus.Delivered,
            _ => null
        };

        if (allowed is null)
        {
            throw new ConflictException($"Order {Id} is already {StatusInWords}, so its status cannot change.");
        }

        if (next != allowed)
        {
            throw new ConflictException($"Order {Id} is {StatusInWords}. Its next status can only be {allowed}.");
        }

        ChangeStatus(next, changedAt);
    }

    /// <exception cref="ConflictException">The restaurant has started on the order, or it is finished.</exception>
    public void Cancel(string reason, DateTimeOffset cancelledAt)
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new ConflictException($"Order {Id} is already cancelled.");
        }

        if (Status != OrderStatus.Placed)
        {
            throw new ConflictException($"Order {Id} is already {StatusInWords}, so it cannot be cancelled.");
        }

        CancellationReason = Guard.RequireText(reason, MaxCancellationReasonLength, nameof(reason));
        CancelledAt = cancelledAt;
        ChangeStatus(OrderStatus.Cancelled, cancelledAt);
    }

    private void ChangeStatus(OrderStatus status, DateTimeOffset changedAt)
    {
        Status = status;
        StatusChangedAt = changedAt;
    }

    private string StatusInWords => Status switch
    {
        OrderStatus.Preparing => "being prepared",
        OrderStatus.OutForDelivery => "out for delivery",
        _ => Status.ToString().ToLowerInvariant()
    };

    // The API has already checked these. Failing here means that check was missed, which is a bug.
    private static void RequireValidItems(IReadOnlyCollection<OrderItem> items)
    {
        if (items.Count is < 1 or > MaxDishes
            || items.Any(item => item.Quantity is < 1 or > MaxQuantity)
            || items.DistinctBy(item => item.DishId).Count() != items.Count)
        {
            throw new ArgumentException(
                $"An order needs 1 to {MaxDishes} different dishes, with 1 to {MaxQuantity} of each.", nameof(items));
        }
    }

    /// <summary>Reports every problem dish at once, so the customer can fix them all in one go.</summary>
    private static void RequireOrderable(
        IEnumerable<OrderItem> items, Dictionary<int, Dish> dishesById, int restaurantId)
    {
        var problems = items
            .Select(item => dishesById.TryGetValue(item.DishId, out var dish) switch
            {
                false => $"dish {item.DishId} does not exist",
                true when dish!.RestaurantId != restaurantId => $"{dish.Name} (dish {dish.Id}) is from another restaurant",
                true when !dish!.IsAvailable => $"{dish.Name} (dish {dish.Id}) is unavailable",
                _ => null
            })
            .Where(problem => problem is not null)
            .ToList();

        if (problems.Count > 0)
        {
            throw new BusinessRuleException($"Some dishes cannot be ordered: {string.Join("; ", problems)}.");
        }
    }
}
