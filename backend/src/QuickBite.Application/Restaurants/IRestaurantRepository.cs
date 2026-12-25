using QuickBite.Domain.Restaurants;

namespace QuickBite.Application.Restaurants;

/// <summary>Loads and adds restaurants that are about to be changed.</summary>
public interface IRestaurantRepository
{
    Task<Restaurant?> FindAsync(int id, CancellationToken cancellationToken);

    void Add(Restaurant restaurant);
}
