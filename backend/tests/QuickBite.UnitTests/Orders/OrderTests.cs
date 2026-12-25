using QuickBite.Domain.Common;
using QuickBite.Domain.Dishes;
using QuickBite.Domain.Orders;
using QuickBite.Domain.Restaurants;

namespace QuickBite.UnitTests.Orders;

public class OrderTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DeliveryFeePolicy Delivery = new(Fee: 40m, FreeFrom: 500m);

    private readonly Restaurant _restaurant = WithId(Restaurant.Onboard("Spice Hub", "Noida", Now), 1);

    public OrderTests() => _restaurant.Open();

    [Fact]
    public void Place_CopiesNamesAndPrices_AndWorksOutTheTotals()
    {
        var order = Place([new(1, 2), new(2, 1)], CreateDish(1, "Dal", 99.99m), CreateDish(2, "Naan", 55m));

        Assert.Equal((7, 1, OrderStatus.Placed, Now), (order.CustomerId, order.RestaurantId, order.Status, order.PlacedAt));
        Assert.Equal(
            [(1, "Dal", 99.99m, 2, 199.98m), (2, "Naan", 55m, 1, 55m)],
            order.Lines.Select(l => (l.DishId, l.DishName, l.UnitPrice, l.Quantity, l.LineTotal)));
        Assert.Equal((254.98m, 40m, 294.98m), (order.Subtotal, order.DeliveryFee, order.Total));
    }

    // The three examples in the assignment.
    [Theory]
    [InlineData("320.00", "40.00", "360.00")]
    [InlineData("499.99", "40.00", "539.99")]
    [InlineData("500.00", "0.00", "500.00")]
    public void Place_ChargesDeliveryOnlyBelowTheFreeLimit(string subtotal, string fee, string total)
    {
        var order = Place([new(1, 1)], CreateDish(1, "Dal", decimal.Parse(subtotal)));

        Assert.Equal((decimal.Parse(fee), decimal.Parse(total)), (order.DeliveryFee, order.Total));
    }

    [Fact]
    public void Place_LaterDishChanges_DoNotReachTheOrder()
    {
        var dish = CreateDish(1, "Dal", 100m);
        var order = Place([new(1, 1)], dish);

        dish.Edit("Dal Makhani", null, 300m, DishCategory.MainCourse, isVegetarian: true);

        Assert.Equal(("Dal", 100m, 140m), (order.Lines[0].DishName, order.Lines[0].UnitPrice, order.Total));
    }

    [Fact]
    public void Place_RestaurantClosed_IsRefused()
    {
        _restaurant.Close();

        var refusal = Assert.Throws<BusinessRuleException>(() => Place([new(1, 1)], CreateDish(1, "Dal", 100m)));

        Assert.Equal("Spice Hub is closed and is not taking orders right now.", refusal.Message);
    }

    [Fact]
    public void Place_ProblemDishes_AreAllNamedWithTheReason()
    {
        var unavailable = CreateDish(2, "Naan", 55m);
        unavailable.MakeUnavailable();

        var refusal = Assert.Throws<BusinessRuleException>(() => Place(
            [new(1, 1), new(2, 1), new(3, 1), new(4, 1)],
            CreateDish(1, "Dal", 100m), unavailable, CreateDish(3, "Dosa", 140m, restaurantId: 2)));

        Assert.Equal(
            "Some dishes cannot be ordered: Naan (dish 2) is unavailable; Dosa (dish 3) is from another restaurant; dish 4 does not exist.",
            refusal.Message);
    }

    public static TheoryData<OrderItem[]> InvalidItems => new()
    {
        Array.Empty<OrderItem>(),
        Enumerable.Range(1, 21).Select(id => new OrderItem(id, 1)).ToArray(),
        new[] { new OrderItem(1, 0) },
        new[] { new OrderItem(1, 11) },
        new[] { new OrderItem(1, 1), new OrderItem(1, 2) }
    };

    [Theory]
    [MemberData(nameof(InvalidItems))]
    public void Place_InvalidItems_AreRefused(OrderItem[] items)
    {
        Assert.Throws<ArgumentException>(() => Place(items));
    }

    [Fact]
    public void Place_AtTheLimits_IsAccepted()
    {
        var dishes = Enumerable.Range(1, 20).Select(id => CreateDish(id, $"Dish {id}", 10_000m)).ToArray();

        var order = Place([.. dishes.Select(dish => new OrderItem(dish.Id, 10))], dishes);

        Assert.Equal(2_000_000m, order.Total);
    }

    public static TheoryData<OrderStatus, OrderStatus> EveryMove()
    {
        var moves = new TheoryData<OrderStatus, OrderStatus>();
        foreach (var from in Enum.GetValues<OrderStatus>())
        {
            foreach (var to in Enum.GetValues<OrderStatus>().Where(to => to != OrderStatus.Cancelled))
            {
                moves.Add(from, to);
            }
        }

        return moves;
    }

    // Every pair of statuses, so no change is allowed by accident.
    [Theory]
    [MemberData(nameof(EveryMove))]
    public void MoveTo_OnlyAllowsTheNextStep(OrderStatus from, OrderStatus to)
    {
        var order = InStatus(from);
        var before = order.StatusChangedAt;
        var allowed = (from, to) is (OrderStatus.Placed, OrderStatus.Preparing)
            or (OrderStatus.Preparing, OrderStatus.OutForDelivery)
            or (OrderStatus.OutForDelivery, OrderStatus.Delivered);

        if (allowed)
        {
            order.MoveTo(to, Now.AddHours(1));
            Assert.Equal((to, Now.AddHours(1)), (order.Status, order.StatusChangedAt));
        }
        else
        {
            Assert.Throws<ConflictException>(() => order.MoveTo(to, Now.AddHours(1)));
            Assert.Equal((from, before), (order.Status, order.StatusChangedAt));
        }
    }

    [Theory]
    [InlineData(OrderStatus.Placed, OrderStatus.Delivered, "Order 5 is placed. Its next status can only be Preparing.")]
    [InlineData(OrderStatus.OutForDelivery, OrderStatus.Preparing, "Order 5 is out for delivery. Its next status can only be Delivered.")]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Preparing, "Order 5 is already cancelled, so its status cannot change.")]
    public void MoveTo_Refused_SaysWhatIsPossible(OrderStatus from, OrderStatus to, string message)
    {
        Assert.Equal(message, Assert.Throws<ConflictException>(() => InStatus(from).MoveTo(to, Now)).Message);
    }

    [Fact]
    public void MoveTo_Cancelled_IsABug()
    {
        Assert.Throws<ArgumentException>(() => InStatus(OrderStatus.Placed).MoveTo(OrderStatus.Cancelled, Now));
    }

    [Fact]
    public void Cancel_WhilePlaced_CancelsAndRecordsWhen()
    {
        var order = InStatus(OrderStatus.Placed);
        Assert.Null(order.StatusChangedAt);

        order.Cancel("  Ordered twice ", Now.AddMinutes(2));

        Assert.Equal((OrderStatus.Cancelled, Now.AddMinutes(2)), (order.Status, order.StatusChangedAt));
        Assert.Equal(("Ordered twice", Now.AddMinutes(2)), (order.CancellationReason, order.CancelledAt));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(251)]
    public void Cancel_ReasonMissingOrTooLong_ChangesNothing(int length)
    {
        var order = InStatus(OrderStatus.Placed);

        Assert.ThrowsAny<ArgumentException>(() => order.Cancel(new string('a', length), Now));

        Assert.Equal((OrderStatus.Placed, null, null), (order.Status, order.CancelledAt, order.StatusChangedAt));
    }

    [Theory]
    [InlineData(OrderStatus.Preparing, "Order 5 is already being prepared, so it cannot be cancelled.")]
    [InlineData(OrderStatus.OutForDelivery, "Order 5 is already out for delivery, so it cannot be cancelled.")]
    [InlineData(OrderStatus.Delivered, "Order 5 is already delivered, so it cannot be cancelled.")]
    [InlineData(OrderStatus.Cancelled, "Order 5 is already cancelled.")]
    public void Cancel_AnyLater_IsRefusedSayingWhy(OrderStatus from, string message)
    {
        var order = InStatus(from);

        var refusal = Assert.Throws<ConflictException>(() => order.Cancel("Too slow", Now.AddHours(1)));

        Assert.Equal(message, refusal.Message);
        Assert.Equal(from, order.Status);
    }

    /// <summary>Order 5, brought to a status the same way a real order gets there.</summary>
    private Order InStatus(OrderStatus status)
    {
        var order = WithId(Place([new(1, 1)], CreateDish(1, "Dal", 100m)), 5);

        if (status == OrderStatus.Cancelled)
        {
            order.Cancel("Ordered twice", Now);
            return order;
        }

        while (order.Status != status)
        {
            order.MoveTo(order.Status + 1, Now);
        }

        return order;
    }

    private Order Place(OrderItem[] items, params Dish[] dishes) =>
        Order.Place(customerId: 7, _restaurant, items, dishes, Delivery, Now);

    private static Dish CreateDish(int id, string name, decimal price, int restaurantId = 1) =>
        WithId(Dish.Create(restaurantId, name, null, price, DishCategory.MainCourse, isVegetarian: true), id);

    // Normally the database gives the Id.
    private static T WithId<T>(T entity, int id)
    {
        typeof(T).GetProperty("Id")!.SetValue(entity, id);
        return entity;
    }
}
