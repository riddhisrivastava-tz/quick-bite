using QuickBite.Application.Common;

namespace QuickBite.Application.Restaurants;

/// <summary>US-04: a restaurant manager opens or closes the restaurant.</summary>
public sealed class SetRestaurantOpenHandler(IRestaurantRepository restaurants, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(int id, bool isOpen, CancellationToken cancellationToken)
    {
        var restaurant = await restaurants.FindAsync(id, cancellationToken) ?? throw RestaurantErrors.NotFound(id);

        if (isOpen)
        {
            restaurant.Open();
        }
        else
        {
            restaurant.Close();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
