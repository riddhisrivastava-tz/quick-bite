using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.Application.Common;
using QuickBite.Application.Customers;
using QuickBite.Application.Dishes;
using QuickBite.Application.Orders;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Common;
using QuickBite.Domain.Orders;

namespace QuickBite.IntegrationTests.Orders;

/// <summary>US-13, US-14 and US-16. Each test has its own newly placed order.</summary>
[Collection(ApiCollection.Name)]
public class OrderStatusApiTests(QuickBiteApiFactory api) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = api.CreateClient();
    private OrderDetails _order = null!;

    public async Task InitializeAsync()
    {
        var customer = await CreateAsync<CustomerDetails>("/api/customers",
            new { fullName = "Asha Rao", email = $"{Guid.NewGuid():N}@example.com", phone = "9876543210" });
        var restaurant = await CreateAsync<RestaurantDetails>("/api/restaurants", new { name = "Spice Hub", city = "Status tests" });
        (await _client.PutAsJsonAsync($"/api/restaurants/{restaurant.Id}/open-status", new { isOpen = true })).EnsureSuccessStatusCode();
        var dish = await CreateAsync<DishDetails>(
            $"/api/restaurants/{restaurant.Id}/dishes", new { name = "Dal", price = 100m, category = "MainCourse" });
        _order = await CreateAsync<OrderDetails>("/api/orders",
            new { customerId = customer.Id, restaurantId = restaurant.Id, items = new[] { new { dishId = dish.Id, quantity = 2 } } });
    }

    public Task DisposeAsync() => Task.CompletedTask;

    /// <summary>Figure 4 of the assignment, start to finish.</summary>
    [Fact]
    public async Task Journey_LateCancellationIsRefused_AndTheOrderIsStillDelivered()
    {
        Assert.Null(_order.StatusChangedAt);

        await AssertChangedAsync(await MoveAsync("Preparing"), OrderStatus.Preparing);
        await AssertRefusedAsync(await CancelAsync(), HttpStatusCode.Conflict,
            $"Order {_order.Id} is already being prepared, so it cannot be cancelled.");
        await AssertChangedAsync(await MoveAsync("OutForDelivery"), OrderStatus.OutForDelivery);
        var delivered = await AssertChangedAsync(await MoveAsync("Delivered"), OrderStatus.Delivered);

        // Only the status and its time are different. What was charged is not.
        Assert.Equivalent(
            _order with { Status = OrderStatus.Delivered, StatusChangedAt = delivered.StatusChangedAt },
            await GetAsync(), strict: true);
    }

    [Fact]
    public async Task Move_SkippingAStep_GoingBackOrRepeating_Returns409_AndChangesNothing()
    {
        await AssertRefusedAsync(await MoveAsync("OutForDelivery"), HttpStatusCode.Conflict,
            $"Order {_order.Id} is placed. Its next status can only be Preparing.");
        var changed = await AssertChangedAsync(await MoveAsync("preparing"), OrderStatus.Preparing);

        foreach (var status in new[] { "Placed", "Preparing", "Delivered" })
        {
            await AssertRefusedAsync(await MoveAsync(status), HttpStatusCode.Conflict,
                $"Order {_order.Id} is being prepared. Its next status can only be OutForDelivery.");
        }

        var order = await GetAsync();
        Assert.Equal((OrderStatus.Preparing, changed.StatusChangedAt), (order.Status, order.StatusChangedAt));
    }

    [Fact]
    public async Task Cancel_WhilePlaced_IsFinal()
    {
        await AssertChangedAsync(await CancelAsync(), OrderStatus.Cancelled);

        await AssertRefusedAsync(await CancelAsync(), HttpStatusCode.Conflict,
            $"Order {_order.Id} is already cancelled.");
        await AssertRefusedAsync(await MoveAsync("Preparing"), HttpStatusCode.Conflict,
            $"Order {_order.Id} is already cancelled, so its status cannot change.");
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "status": "Eaten" }""")]
    [InlineData("""{ "status": "1" }""")]
    [InlineData("""{ "status": "Cancelled" }""")]
    public async Task Move_InvalidStatus_Returns400(string body)
    {
        var response = await _client.PutAsync(
            $"/api/orders/{_order.Id}/status", new StringContent(body, null, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        var message = Assert.Single(problem!.Errors["Status"]);
        if (body.Contains("Cancelled"))
        {
            Assert.Contains("POST /api/orders/{id}/cancel", message);
        }
    }

    [Fact]
    public async Task UnknownOrder_Returns404()
    {
        await AssertRefusedAsync(await _client.PostAsJsonAsync("/api/orders/999999/cancel", new { reason = "Ordered twice" }),
            HttpStatusCode.NotFound, "Order 999999 was not found.");
        await AssertRefusedAsync(await _client.PutAsJsonAsync("/api/orders/999999/status", new { status = "Preparing" }),
            HttpStatusCode.NotFound, "Order 999999 was not found.");
    }

    // ---- US-16 Reason for cancellation

    [Fact]
    public async Task Cancel_StoresTheReasonAndTime_AndTheOrderShowsThem()
    {
        Assert.Equal((null, null), (_order.CancellationReason, _order.CancelledAt));
        var reason = new string('a', 249) + "é";

        var cancelled = await AssertChangedAsync(await CancelAsync(reason), OrderStatus.Cancelled);

        var order = await GetAsync();
        Assert.Equal((reason, cancelled.StatusChangedAt), (order.CancellationReason, order.CancelledAt));
    }

    [Fact]
    public async Task Cancel_WithoutAUsableReason_Returns400_AndTheOrderStaysPlaced()
    {
        foreach (var response in new[]
        {
            await _client.PostAsync($"/api/orders/{_order.Id}/cancel", null),
            await CancelAsync(null),
            await CancelAsync("   "),
            await CancelAsync(new string('a', 251)),
            await CancelAsync("a\0b")
        })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Contains("Reason", (await response.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors.Keys);
        }

        Assert.Equal(OrderStatus.Placed, (await GetAsync()).Status);
    }

    // ---- two people changing one order

    [Fact]
    public async Task CancelAndPrepare_BothReadBeforeEitherSaves_TheSecondIsAConflict()
    {
        using var customer = api.Services.CreateScope();
        using var restaurant = api.Services.CreateScope();
        var cancelled = await FindAsync(customer);
        var preparing = await FindAsync(restaurant);

        cancelled.Cancel("Ordered twice", DateTimeOffset.UtcNow);
        await SaveAsync(customer);
        preparing.MoveTo(OrderStatus.Preparing, DateTimeOffset.UtcNow);

        await Assert.ThrowsAsync<ConflictException>(() => SaveAsync(restaurant));
        Assert.Equal(OrderStatus.Cancelled, (await GetAsync()).Status);
    }

    [Fact]
    public async Task CancelAndPrepare_ManyAtOnce_ExactlyOneSucceeds()
    {
        var responses = await Task.WhenAll(
            Enumerable.Range(0, 8).Select(i => i % 2 == 0 ? CancelAsync() : MoveAsync("Preparing")));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    // ---- helpers

    private async Task<Order> FindAsync(IServiceScope scope) =>
        (await scope.ServiceProvider.GetRequiredService<IOrderRepository>().FindAsync(_order.Id, CancellationToken.None))!;

    private static Task SaveAsync(IServiceScope scope) =>
        scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);

    private Task<HttpResponseMessage> MoveAsync(string status) =>
        _client.PutAsJsonAsync($"/api/orders/{_order.Id}/status", new { status });

    private Task<HttpResponseMessage> CancelAsync(string? reason = "Ordered twice") =>
        _client.PostAsJsonAsync($"/api/orders/{_order.Id}/cancel", new { reason });

    private async Task<OrderDetails> GetAsync() =>
        (await _client.GetFromJsonAsync<OrderDetails>($"/api/orders/{_order.Id}", Json))!;

    private async Task<T> CreateAsync<T>(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    private async Task<OrderStatusDetails> AssertChangedAsync(HttpResponseMessage response, OrderStatus status)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var changed = (await response.Content.ReadFromJsonAsync<OrderStatusDetails>(Json))!;
        Assert.Equal((_order.Id, status), (changed.Id, changed.Status));
        Assert.InRange(changed.StatusChangedAt!.Value, _order.PlacedAt, DateTimeOffset.UtcNow.AddSeconds(1));
        return changed;
    }

    private static async Task AssertRefusedAsync(HttpResponseMessage response, HttpStatusCode status, string detail)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(detail, (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);
    }
}
