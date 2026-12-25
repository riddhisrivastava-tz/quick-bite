using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using QuickBite.Domain.Orders;
using QuickBite.Infrastructure.Persistence;
using QuickBite.Infrastructure.Persistence.Orders;

namespace QuickBite.IntegrationTests;

/// <summary>Sprint 2 upgrades a live database. This fills one the way Sprint 1 left it, then upgrades it.</summary>
[Collection(ApiCollection.Name)]
public class UpgradeTests(QuickBiteApiFactory api)
{
    private const string LastSprint1Migration = "AddOrderStatusChangedAt";
    private static readonly string[] Tables = ["Restaurants", "Dishes", "Customers", "Orders", "OrderLines"];
    private static readonly string[] AddedColumns = ["IsVegetarian", "CancellationReason", "CancelledAt"];

    [Fact]
    public async Task Sprint1Database_IsUpgraded_WithNoDataLost()
    {
        await using var db = await CreateEmptyDatabaseAsync();
        await db.Database.MigrateAsync(LastSprint1Migration);
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Restaurants" ("Name", "City", "IsOpen", "JoinedAt") VALUES ('Spice Hub', 'Noida', true, now());
            INSERT INTO "Dishes" ("RestaurantId", "Name", "Description", "Price", "Category", "IsAvailable")
                VALUES (1, 'Dal', 'Yellow lentils', 99.99, 'MainCourse', true), (1, 'Naan', NULL, 55, 'MainCourse', false);
            INSERT INTO "Customers" ("FullName", "Email", "Phone", "JoinedAt")
                VALUES ('Asha Rao', 'asha@example.com', '9876543210', now());
            INSERT INTO "Orders" ("CustomerId", "RestaurantId", "Status", "Subtotal", "DeliveryFee", "Total", "PlacedAt", "StatusChangedAt")
                VALUES (1, 1, 'Placed', 199.98, 40, 239.98, now(), NULL), (1, 1, 'Cancelled', 55, 40, 95, now(), now());
            INSERT INTO "OrderLines" ("OrderId", "DishId", "DishName", "UnitPrice", "Quantity", "LineTotal")
                VALUES (1, 1, 'Dal', 99.99, 2, 199.98), (2, 2, 'Naan', 55, 1, 55);
            """);
        var before = await ReadEverythingAsync(db);

        await db.Database.MigrateAsync();

        Assert.Equal(8, before.Count);
        Assert.Equal(before, await ReadEverythingAsync(db));
        Assert.Equal([false, false], await db.Dishes.Select(d => d.IsVegetarian).ToListAsync());
        // An order cancelled in Sprint 1 still opens. Nobody asked for a reason then, so it has none.
        var cancelled = await new OrderQueries(db).FindAsync(2, CancellationToken.None);
        Assert.Equal((OrderStatus.Cancelled, null, null), (cancelled!.Status, cancelled.CancellationReason, cancelled.CancelledAt));
    }

    private async Task<QuickBiteDbContext> CreateEmptyDatabaseAsync()
    {
        using var scope = api.Services.CreateScope();
        var main = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>().Database;
        await main.ExecuteSqlAsync($"CREATE DATABASE upgrade");

        var connection = new NpgsqlConnectionStringBuilder(main.GetConnectionString()) { Database = "upgrade" };
        return new QuickBiteDbContext(
            new DbContextOptionsBuilder<QuickBiteDbContext>().UseNpgsql(connection.ConnectionString).Options);
    }

    /// <summary>Every row of every table as JSON, without the columns that Sprint 2 adds.</summary>
    private static async Task<List<string>> ReadEverythingAsync(QuickBiteDbContext db)
    {
        await using var connection = new NpgsqlConnection(db.Database.GetConnectionString());
        await connection.OpenAsync();
        var rows = new List<string>();
        foreach (var table in Tables)
        {
            await using var command = new NpgsqlCommand(
                $"""SELECT (to_jsonb(t) - @added)::text FROM "{table}" t ORDER BY "Id" """, connection);
            command.Parameters.AddWithValue("added", AddedColumns);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                rows.Add($"{table}: {reader.GetString(0)}");
            }
        }

        return rows;
    }
}
