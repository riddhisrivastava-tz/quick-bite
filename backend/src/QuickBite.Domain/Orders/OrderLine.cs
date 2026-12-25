using QuickBite.Domain.Dishes;

namespace QuickBite.Domain.Orders;

/// <summary>One dish in an order. The name and price are copies, so later menu changes never reach it.</summary>
public sealed class OrderLine
{
    private OrderLine(int dishId, string dishName, decimal unitPrice, int quantity, decimal lineTotal)
    {
        DishId = dishId;
        DishName = dishName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = lineTotal;
    }

    public int Id { get; private set; }

    public int DishId { get; private set; }

    public string DishName { get; private set; }

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineTotal { get; private set; }

    internal static OrderLine For(Dish dish, int quantity) =>
        new(dish.Id, dish.Name, dish.Price, quantity, dish.Price * quantity);
}
