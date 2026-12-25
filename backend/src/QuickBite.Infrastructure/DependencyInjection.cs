using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.Application.Common;
using QuickBite.Application.Customers;
using QuickBite.Application.Dishes;
using QuickBite.Application.Orders;
using QuickBite.Application.Restaurants;
using QuickBite.Infrastructure.Persistence;
using QuickBite.Infrastructure.Persistence.Customers;
using QuickBite.Infrastructure.Persistence.Dishes;
using QuickBite.Infrastructure.Persistence.Orders;
using QuickBite.Infrastructure.Persistence.Restaurants;

namespace QuickBite.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The setting ConnectionStrings:QuickBite is missing. It is set in appsettings.Development.json " +
                "for local use; elsewhere, set the environment variable ConnectionStrings__QuickBite.");
        }

        services.AddDbContext<QuickBiteDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<QuickBiteDbContext>());

        services.AddScoped<IRestaurantRepository, RestaurantRepository>();
        services.AddScoped<IRestaurantQueries, RestaurantQueries>();
        services.AddScoped<IDishRepository, DishRepository>();
        services.AddScoped<IMenuQueries, MenuQueries>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderQueries, OrderQueries>();

        return services;
    }
}
