using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Dishes;
using QuickBite.Domain.Dishes;

namespace QuickBite.Infrastructure.Persistence.Dishes;

public sealed class DishRepository(QuickBiteDbContext db) : IDishRepository
{
    public Task<Dish?> FindAsync(int restaurantId, int dishId, CancellationToken cancellationToken) =>
        db.Dishes.FirstOrDefaultAsync(d => d.Id == dishId && d.RestaurantId == restaurantId, cancellationToken);

    public void Add(Dish dish) => db.Dishes.Add(dish);
}
