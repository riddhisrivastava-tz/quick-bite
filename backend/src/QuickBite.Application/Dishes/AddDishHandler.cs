using QuickBite.Application.Common;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Dishes;

namespace QuickBite.Application.Dishes;

/// <summary>US-05: a restaurant manager adds a dish to the menu.</summary>
public sealed class AddDishHandler(IRestaurantRepository restaurants, IDishRepository dishes, IUnitOfWork unitOfWork)
{
    public async Task<DishDetails> HandleAsync(
        int restaurantId, string name, string? description, decimal price, DishCategory category, bool isVegetarian,
        CancellationToken cancellationToken)
    {
        if (await restaurants.FindAsync(restaurantId, cancellationToken) is null)
        {
            throw RestaurantErrors.NotFound(restaurantId);
        }

        var dish = Dish.Create(restaurantId, name, description, price, category, isVegetarian);

        dishes.Add(dish);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DishDetails(
            dish.Id, dish.Name, dish.Description, dish.Price, dish.Category, dish.IsVegetarian, dish.IsAvailable);
    }
}
