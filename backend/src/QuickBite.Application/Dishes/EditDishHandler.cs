using QuickBite.Application.Common;
using QuickBite.Domain.Dishes;

namespace QuickBite.Application.Dishes;

/// <summary>US-06: a restaurant manager changes a dish's name, description, price or category.</summary>
public sealed class EditDishHandler(IDishRepository dishes, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(
        int restaurantId, int dishId, string name, string? description, decimal price, DishCategory category,
        CancellationToken cancellationToken)
    {
        var dish = await dishes.FindAsync(restaurantId, dishId, cancellationToken)
            ?? throw DishErrors.NotFound(restaurantId, dishId);

        dish.Edit(name, description, price, category);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
