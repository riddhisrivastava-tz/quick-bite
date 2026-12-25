using QuickBite.Domain.Common;

namespace QuickBite.Application.Restaurants;

public static class RestaurantErrors
{
    public static NotFoundException NotFound(int id) => new($"Restaurant {id} was not found.");
}
