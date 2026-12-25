using QuickBite.Domain.Common;

namespace QuickBite.Application.Dishes;

public static class DishErrors
{
    public static NotFoundException NotFound(int restaurantId, int dishId) =>
        new($"Dish {dishId} was not found on the menu of restaurant {restaurantId}.");
}
