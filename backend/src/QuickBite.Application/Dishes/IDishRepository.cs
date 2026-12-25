using QuickBite.Domain.Dishes;

namespace QuickBite.Application.Dishes;

/// <summary>Loads and adds dishes that are about to be changed.</summary>
public interface IDishRepository
{
    /// <summary>Finds a dish only if it is on this restaurant's menu.</summary>
    Task<Dish?> FindAsync(int restaurantId, int dishId, CancellationToken cancellationToken);

    /// <summary>Finds dishes from any restaurant. Ids that do not exist are left out.</summary>
    Task<IReadOnlyList<Dish>> FindManyAsync(IReadOnlyCollection<int> dishIds, CancellationToken cancellationToken);

    void Add(Dish dish);
}
