using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Infrastructure.Persistence.Restaurants;

public sealed class RestaurantRepository(QuickBiteDbContext db) : IRestaurantRepository
{
    public Task<Restaurant?> FindAsync(int id, CancellationToken cancellationToken) =>
        db.Restaurants.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public void Add(Restaurant restaurant) => db.Restaurants.Add(restaurant);
}
