using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using QuickBite.Application.Customers;
using QuickBite.Application.Dishes;
using QuickBite.Application.Orders;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Orders;
using QuickBite.Infrastructure.Persistence;
using QuickBite.Infrastructure.Persistence.Orders;

namespace QuickBite.IntegrationTests.Orders;

/// <summary>Each test has its own customer and its own open restaurant.</summary>
[Collection(ApiCollection.Name)]
public class OrdersApiTests(QuickBiteApiFactory api) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = api.CreateClient();
    private int _customerId;
    private int _restaurantId;

    public async Task InitializeAsync()
    {
        _customerId = (await CreateAsync<CustomerDetails>("/api/customers",
            new { fullName = "Asha Rao", email = $"{Guid.NewGuid():N}@example.com", phone = "9876543210" })).Id;
        _restaurantId = await AddRestaurantAsync("Spice Hub");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    // ---- US-10 Place an order

    [Fact]
    public async Task Place_Valid_Returns201WithTheFullOrder_AndLocationFetchesTheSame()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);
        var naan = await AddDishAsync("Naan", 55m);
        var dal = await AddDishAsync("Dal", 99.99m);

        var response = await PlaceAsync((dal, 2), (naan, 1));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("\"status\":\"Placed\"", await response.Content.ReadAsStringAsync());
        var order = await ReadOrderAsync(response);
        Assert.Equal((OrderStatus.Placed, "Asha Rao", "Spice Hub"), (order.Status, order.CustomerName, order.RestaurantName));
        Assert.Equal((_customerId, _restaurantId), (order.CustomerId, order.RestaurantId));
        Assert.Equal([new(dal, "Dal", 99.99m, 2, 199.98m), new(naan, "Naan", 55m, 1, 55m)], order.Lines);
        Assert.Equal((254.98m, 40m, 294.98m), (order.Subtotal, order.DeliveryFee, order.Total));
        Assert.InRange(order.PlacedAt, before, DateTimeOffset.UtcNow.AddSeconds(1));

        var fetched = await _client.GetFromJsonAsync<OrderDetails>(response.Headers.Location, Json);
        Assert.Equivalent(order, fetched, strict: true);
    }

    [Fact]
    public async Task DeliveryFee_ReturnsTheConfiguredValues() =>
        Assert.Equal("""{"fee":40,"freeFrom":500}""", await _client.GetStringAsync("/api/delivery-fee"));

    [Theory]
    [InlineData("499.99", "40", "539.99")]
    [InlineData("500", "0", "500")]
    public async Task Place_DeliveryIsFreeFrom500(string price, string fee, string total)
    {
        var order = await ReadOrderAsync(await PlaceAsync((await AddDishAsync("Thali", decimal.Parse(price)), 1)));

        Assert.Equal((decimal.Parse(fee), decimal.Parse(total)), (order.DeliveryFee, order.Total));
    }

    [Fact]
    public async Task Place_DeliveryFeeAndLimit_ComeFromConfiguration()
    {
        var dish = await AddDishAsync("Dal", 100m);
        using var configured = api.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Delivery:Fee", "25.50");
            builder.UseSetting("Delivery:FreeFrom", "200");
        });
        var client = configured.CreateClient();

        var below = await ReadOrderAsync(await client.PostAsJsonAsync("/api/orders", Body((dish, 1))));
        var atLimit = await ReadOrderAsync(await client.PostAsJsonAsync("/api/orders", Body((dish, 2))));

        Assert.Equal((25.50m, 0m), (below.DeliveryFee, atLimit.DeliveryFee));
    }

    public static TheoryData<string, string> InvalidOrders => new()
    {
        { """{ "restaurantId": 1, "items": [{ "dishId": 1, "quantity": 1 }] }""", "CustomerId" },
        { """{ "customerId": 1, "items": [{ "dishId": 1, "quantity": 1 }] }""", "RestaurantId" },
        { """{ "customerId": 1, "restaurantId": 1 }""", "Items" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [] }""", "Items" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [null] }""", "Items" },
        { $$"""{ "customerId": 1, "restaurantId": 1, "items": [{{string.Join(",", Enumerable.Range(1, 21).Select(id => $$"""{ "dishId": {{id}}, "quantity": 1 }"""))}}] }""", "Items" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [{ "dishId": 5, "quantity": 1 }, { "dishId": 5, "quantity": 2 }] }""", "Items" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [{ "dishId": 5, "quantity": 0 }] }""", "Items[0].Quantity" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [{ "dishId": 5, "quantity": 11 }] }""", "Items[0].Quantity" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [{ "dishId": 5 }] }""", "Items[0].Quantity" },
        { """{ "customerId": 1, "restaurantId": 1, "items": [{ "quantity": 1 }] }""", "Items[0].DishId" }
    };

    [Theory]
    [MemberData(nameof(InvalidOrders))]
    public async Task Place_InvalidRequest_Returns400NamingTheField(string body, string field)
    {
        var response = await _client.PostAsync("/api/orders", new StringContent(body, null, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains(field, problem!.Errors.Keys);
    }

    [Fact]
    public async Task Place_UnknownCustomerOrRestaurant_Returns404()
    {
        var items = new[] { new { dishId = await AddDishAsync("Dal", 100m), quantity = 1 } };

        await AssertRefusedAsync(
            await _client.PostAsJsonAsync("/api/orders", new { customerId = 999999, restaurantId = _restaurantId, items }),
            HttpStatusCode.NotFound, "Customer 999999 was not found.");
        await AssertRefusedAsync(
            await _client.PostAsJsonAsync("/api/orders", new { customerId = _customerId, restaurantId = 999999, items }),
            HttpStatusCode.NotFound, "Restaurant 999999 was not found.");
    }

    [Fact]
    public async Task Place_RestaurantClosed_Returns422_AndSavesNothing()
    {
        var dish = await AddDishAsync("Dal", 100m);
        await PutAsync($"/api/restaurants/{_restaurantId}/open-status", new { isOpen = false });

        await AssertRefusedAsync(await PlaceAsync((dish, 1)),
            HttpStatusCode.UnprocessableEntity, "Spice Hub is closed and is not taking orders right now.");
        Assert.Equal(0, await CountOrdersAsync());
    }

    [Fact]
    public async Task Place_ProblemDishes_Returns422NamingThemAll_AndSavesNothing()
    {
        var good = await AddDishAsync("Dal", 100m);
        var unavailable = await AddDishAsync("Naan", 55m);
        await PutAsync($"/api/restaurants/{_restaurantId}/dishes/{unavailable}/availability", new { isAvailable = false });
        var elsewhere = await AddDishAsync("Dosa", 140m, await AddRestaurantAsync("Dosa Corner"));

        await AssertRefusedAsync(await PlaceAsync((good, 1), (unavailable, 1), (elsewhere, 1), (999999, 1)),
            HttpStatusCode.UnprocessableEntity,
            $"Some dishes cannot be ordered: Naan (dish {unavailable}) is unavailable; " +
            $"Dosa (dish {elsewhere}) is from another restaurant; dish 999999 does not exist.");
        Assert.Equal(0, await CountOrdersAsync());
    }

    // ---- US-06 AC2, US-07 AC2 and US-04 AC3: later changes leave placed orders alone

    [Fact]
    public async Task EditingTheMenuOrClosing_DoesNotChangeAPlacedOrder()
    {
        var dish = await AddDishAsync("Dal", 100m);
        var placed = await ReadOrderAsync(await PlaceAsync((dish, 3)));

        await PutAsync($"/api/restaurants/{_restaurantId}/dishes/{dish}", new { name = "Dal Makhani", price = 300m, category = "Dessert" });
        await PutAsync($"/api/restaurants/{_restaurantId}/dishes/{dish}/availability", new { isAvailable = false });
        await PutAsync($"/api/restaurants/{_restaurantId}/open-status", new { isOpen = false });

        Assert.Equivalent(placed, await _client.GetFromJsonAsync<OrderDetails>($"/api/orders/{placed.Id}", Json), strict: true);
    }

    // ---- Order history is permanent. No endpoint deletes anything, and the database refuses as well.

    [Fact]
    public async Task DeletingACustomerRestaurantOrDishWithOrders_IsRefusedByTheDatabase()
    {
        var dish = await AddDishAsync("Dal", 100m);
        var placed = await ReadOrderAsync(await PlaceAsync((dish, 1)));
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>();

        foreach (var delete in new Func<Task>[]
        {
            () => db.Customers.Where(c => c.Id == _customerId).ExecuteDeleteAsync(),
            () => db.Restaurants.Where(r => r.Id == _restaurantId).ExecuteDeleteAsync(),
            () => db.Dishes.Where(d => d.Id == dish).ExecuteDeleteAsync()
        })
        {
            var refusal = await Assert.ThrowsAsync<PostgresException>(delete);
            Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, refusal.SqlState);
        }

        Assert.Equivalent(placed, await _client.GetFromJsonAsync<OrderDetails>($"/api/orders/{placed.Id}", Json), strict: true);
    }

    // ---- US-11 View an order

    [Fact]
    public async Task Get_UnknownOrder_Returns404()
    {
        await AssertRefusedAsync(await _client.GetAsync("/api/orders/999999"), HttpStatusCode.NotFound, "Order 999999 was not found.");
    }

    [Fact]
    public async Task Get_TakesOneQuery_HoweverManyDishes()
    {
        var items = new List<(int, int)>();
        for (var i = 1; i <= 5; i++)
        {
            items.Add((await AddDishAsync($"Dish {i}", 100m), 1));
        }

        var order = await ReadOrderAsync(await PlaceAsync([.. items]));

        using var scope = api.Services.CreateScope();
        var connection = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>().Database.GetConnectionString();
        var counter = new CommandCounter();
        await using var db = new QuickBiteDbContext(
            new DbContextOptionsBuilder<QuickBiteDbContext>().UseNpgsql(connection).AddInterceptors(counter).Options);

        var details = await new OrderQueries(db).FindAsync(order.Id, CancellationToken.None);

        Assert.Equal(5, details!.Lines.Count);
        Assert.Equal(1, counter.Count);
    }

    private sealed class CommandCounter : DbCommandInterceptor
    {
        public int Count { get; private set; }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            Count++;
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }
    }

    // ---- helpers

    private object Body(params (int DishId, int Quantity)[] items) => new
    {
        customerId = _customerId,
        restaurantId = _restaurantId,
        items = items.Select(item => new { dishId = item.DishId, quantity = item.Quantity })
    };

    private Task<HttpResponseMessage> PlaceAsync(params (int DishId, int Quantity)[] items) =>
        _client.PostAsJsonAsync("/api/orders", Body(items));

    private static async Task<OrderDetails> ReadOrderAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<OrderDetails>(Json))!;
    }

    private async Task<int> AddRestaurantAsync(string name)
    {
        var id = (await CreateAsync<RestaurantDetails>("/api/restaurants", new { name, city = "Order tests" })).Id;
        await PutAsync($"/api/restaurants/{id}/open-status", new { isOpen = true });
        return id;
    }

    private async Task<int> AddDishAsync(string name, decimal price, int? restaurantId = null) =>
        (await CreateAsync<DishDetails>(
            $"/api/restaurants/{restaurantId ?? _restaurantId}/dishes", new { name, price, category = "MainCourse" })).Id;

    private async Task<T> CreateAsync<T>(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    private async Task PutAsync(string url, object body) =>
        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync(url, body)).StatusCode);

    private async Task<int> CountOrdersAsync()
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>();
        return await db.Orders.CountAsync(order => order.CustomerId == _customerId);
    }

    private static async Task AssertRefusedAsync(HttpResponseMessage response, HttpStatusCode status, string detail)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(detail, (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);
    }
}
