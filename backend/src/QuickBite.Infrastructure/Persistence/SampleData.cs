using Microsoft.EntityFrameworkCore;
using QuickBite.Domain.Restaurants;

namespace QuickBite.Infrastructure.Persistence;

/// <summary>Sample data for local development. It is added only to an empty database.</summary>
public static class SampleData
{
    public static async Task AddIfEmptyAsync(QuickBiteDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Restaurants.AnyAsync(cancellationToken))
        {
            return;
        }

        db.Restaurants.AddRange(
            Create("Spice Hub", "Noida", isOpen: true, joinedDay: 1),
            Create("Dosa Corner", "Bengaluru", isOpen: true, joinedDay: 2),
            Create("Biryani House", "Hyderabad", isOpen: true, joinedDay: 3),
            Create("Punjabi Tadka", "Noida", isOpen: true, joinedDay: 4),
            Create("Coastal Kitchen", "Bengaluru", isOpen: true, joinedDay: 5),
            Create("Midnight Rolls", "Noida", isOpen: false, joinedDay: 6));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Restaurant Create(string name, string city, bool isOpen, int joinedDay)
    {
        var restaurant = Restaurant.Onboard(name, city, new DateTimeOffset(2026, 1, joinedDay, 9, 0, 0, TimeSpan.Zero));
        if (isOpen)
        {
            restaurant.Open();
        }

        return restaurant;
    }
}
