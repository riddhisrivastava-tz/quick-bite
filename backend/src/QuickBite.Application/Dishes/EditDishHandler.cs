using QuickBite.Application.Common;
using QuickBite.Domain.Dishes;

namespace QuickBite.Application.Dishes;

/// <summary>US-06: a restaurant manager changes a dish's name, description, price or category, or its vegetarian label (US-15).</summary>
public sealed class EditDishHandler(IDishRepository dishes, IUnitOfWork unitOfWork)
{
    /// <param name="isVegetarian">
    /// Null keeps the current label, so a client from before US-15 that changes a price cannot remove it.
    /// </param>
    public async Task HandleAsync(
        int restaurantId, int dishId, string name, string? description, decimal price, DishCategory category, bool? isVegetarian,
        CancellationToken cancellationToken)
    {
        var dish = await dishes.FindAsync(restaurantId, dishId, cancellationToken)
            ?? throw DishErrors.NotFound(restaurantId, dishId);

        dish.Edit(name, description, price, category, isVegetarian ?? dish.IsVegetarian);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
