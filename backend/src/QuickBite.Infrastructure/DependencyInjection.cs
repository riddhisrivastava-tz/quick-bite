using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.Infrastructure.Persistence;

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

        return services;
    }
}
