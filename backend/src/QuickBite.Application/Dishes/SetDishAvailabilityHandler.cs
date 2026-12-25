using QuickBite.Application.Common;

namespace QuickBite.Application.Dishes;

/// <summary>US-07: a restaurant manager takes a dish off sale, or puts it back.</summary>
public sealed class SetDishAvailabilityHandler(IDishRepository dishes, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(int restaurantId, int dishId, bool isAvailable, CancellationToken cancellationToken)
    {
        var dish = await dishes.FindAsync(restaurantId, dishId, cancellationToken)
            ?? throw DishErrors.NotFound(restaurantId, dishId);

        if (isAvailable)
        {
            dish.MakeAvailable();
        }
        else
        {
            dish.MakeUnavailable();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
