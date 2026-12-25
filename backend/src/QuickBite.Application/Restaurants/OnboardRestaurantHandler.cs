using QuickBite.Application.Common;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Application.Restaurants;

/// <summary>US-01: a platform admin adds a restaurant.</summary>
public sealed class OnboardRestaurantHandler(
    IRestaurantRepository restaurants, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<RestaurantDetails> HandleAsync(string name, string city, CancellationToken cancellationToken)
    {
        var restaurant = Restaurant.Onboard(name, city, clock.GetUtcNowForStorage());

        restaurants.Add(restaurant);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // A new restaurant has no dishes yet.
        return new RestaurantDetails(
            restaurant.Id, restaurant.Name, restaurant.City, restaurant.IsOpen, restaurant.JoinedAt, AvailableDishCount: 0);
    }
}
