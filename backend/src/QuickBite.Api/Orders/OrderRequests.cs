using System.ComponentModel.DataAnnotations;
using QuickBite.Domain.Orders;

namespace QuickBite.Api.Orders;

public sealed class PlaceOrderRequest
{
    [Required]
    public int? CustomerId { get; init; }

    [Required]
    public int? RestaurantId { get; init; }

    [Required, DifferentDishes]
    [Length(1, Order.MaxDishes, ErrorMessage = "An order needs 1 to 20 different dishes.")]
    public IReadOnlyList<OrderItemRequest>? Items { get; init; }

    public IReadOnlyCollection<OrderItem> ToItems() =>
        [.. Items!.Select(item => new OrderItem(item.DishId!.Value, item.Quantity!.Value))];
}

public sealed class OrderItemRequest
{
    [Required]
    public int? DishId { get; init; }

    [Required, Range(1, Order.MaxQuantity)]
    public int? Quantity { get; init; }
}

/// <summary>Rejects a list with the same dish twice, or with an empty entry.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class DifferentDishesAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not IReadOnlyList<OrderItemRequest?> items)
        {
            return ValidationResult.Success;
        }

        if (items.Contains(null))
        {
            return Fail("Every item needs a dish and a quantity.", context);
        }

        var repeated = items.GroupBy(item => item!.DishId).Where(group => group.Key is not null && group.Count() > 1)
            .Select(group => group.Key).ToList();
        return repeated.Count == 0
            ? ValidationResult.Success
            : Fail($"Each dish can appear only once. Repeated: dish {string.Join(", dish ", repeated)}.", context);
    }

    private static ValidationResult Fail(string message, ValidationContext context) => new(message, [context.MemberName!]);
}
