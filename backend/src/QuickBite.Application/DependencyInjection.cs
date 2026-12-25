using Microsoft.Extensions.DependencyInjection;
using QuickBite.Application.Customers;
using QuickBite.Application.Dishes;
using QuickBite.Application.Orders;
using QuickBite.Application.Restaurants;

namespace QuickBite.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<OnboardRestaurantHandler>();
        services.AddScoped<SetRestaurantOpenHandler>();

        services.AddScoped<AddDishHandler>();
        services.AddScoped<EditDishHandler>();
        services.AddScoped<SetDishAvailabilityHandler>();

        services.AddScoped<SignUpHandler>();

        services.AddScoped<PlaceOrderHandler>();
        services.AddScoped<MoveOrderHandler>();
        services.AddScoped<CancelOrderHandler>();

        return services;
    }
}
