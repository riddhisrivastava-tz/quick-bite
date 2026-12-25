using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace QuickBite.IntegrationTests;

/// <summary>
/// Runs the real API in memory against a throwaway PostgreSQL container.
/// Your development database is never touched.
/// </summary>
public sealed class QuickBiteApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17").Build();

    public async Task InitializeAsync()
    {
        await _database.StartAsync();

        // The API only migrates by itself in Development, so build the tables here with the same migrations.
        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>().Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:QuickBite", _database.GetConnectionString());

        // Adds the test-only controllers in this project to the real API.
        builder.ConfigureServices(services =>
            services.AddControllers().AddApplicationPart(typeof(QuickBiteApiFactory).Assembly));
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _database.DisposeAsync();
    }
}

/// <summary>All integration tests share one container, which keeps the run fast.</summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<QuickBiteApiFactory>
{
    public const string Name = "api";
}
