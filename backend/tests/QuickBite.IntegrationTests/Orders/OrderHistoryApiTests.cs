using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.Application.Common;
using QuickBite.Application.Customers;
using QuickBite.Application.Dishes;
using QuickBite.Application.Orders;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Orders;
using QuickBite.Infrastructure.Persistence;

namespace QuickBite.IntegrationTests.Orders;

/// <summary>US-12. Each test has its own customer, and its own restaurant with two dishes.</summary>
[Collection(ApiCollection.Name)]
public class OrderHistoryApiTests(QuickBiteApiFactory api) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = api.CreateClient();
    private int _customerId;
    private int _restaurantId;
    private int _dal;
    private int _naan;

    public async Task InitializeAsync()
    {
        _customerId = await SignUpAsync();
        _restaurantId = (await CreateAsync<RestaurantDetails>("/api/restaurants", new { name = "Spice Hub", city = "History tests" })).Id;
        (await _client.PutAsJsonAsync($"/api/restaurants/{_restaurantId}/open-status", new { isOpen = true })).EnsureSuccessStatusCode();
        _dal = await AddDishAsync("Dal", 100m);
        _naan = await AddDishAsync("Naan", 50m);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task History_ShowsASummary_CountingDifferentDishesAndNotPortions()
    {
        var order = await PlaceAsync(_customerId, (_dal, 3), (_naan, 2));

        var response = await _client.GetAsync($"/api/customers/{_customerId}/orders");

        Assert.DoesNotContain("Naan", await response.Content.ReadAsStringAsync());
        var history = await response.Content.ReadFromJsonAsync<PagedResult<OrderSummary>>(Json);
        Assert.Equal(
            [new OrderSummary(order.Id, _restaurantId, "Spice Hub", 2, 440m, OrderStatus.Placed, order.PlacedAt)],
            history!.Items);
    }

    [Fact]
    public async Task History_IsNewestFirst_OnePageAtATime_AndOnlyThisCustomers()
    {
        var first = (await PlaceAsync(_customerId, (_dal, 1))).Id;
        var second = (await PlaceAsync(_customerId, (_dal, 1))).Id;
        var third = (await PlaceAsync(_customerId, (_dal, 1))).Id;
        await PlaceAsync(await SignUpAsync(), (_dal, 1));

        var pageOne = await HistoryAsync("pageSize=2");
        var pageTwo = await HistoryAsync("pageSize=2&page=2");

        Assert.Equal([third, second], pageOne.Items.Select(o => o.Id));
        Assert.Equal([first], pageTwo.Items.Select(o => o.Id));
        Assert.Equal((3, 2), (pageOne.TotalCount, pageOne.TotalPages));
    }

    [Fact]
    public async Task History_FiltersByStatus()
    {
        var delivered = (await PlaceAsync(_customerId, (_dal, 1))).Id;
        var placed = (await PlaceAsync(_customerId, (_dal, 1))).Id;
        using (var scope = api.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>().Orders
                .Where(o => o.Id == delivered)
                .ExecuteUpdateAsync(set => set.SetProperty(o => o.Status, OrderStatus.Delivered));
        }

        Assert.Equal([delivered], (await HistoryAsync("status=delivered")).Items.Select(o => o.Id));
        Assert.Equal([placed], (await HistoryAsync("status=Placed")).Items.Select(o => o.Id));
        Assert.Empty((await HistoryAsync("status=OutForDelivery")).Items);
    }

    [Fact]
    public async Task History_CustomerWithNoOrders_IsAnEmptyList()
    {
        var history = await HistoryAsync("");

        Assert.Empty(history.Items);
        Assert.Equal(0, history.TotalCount);
    }

    [Fact]
    public async Task History_UnknownCustomer_Returns404()
    {
        var response = await _client.GetAsync("/api/customers/999999/orders");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Customer 999999 was not found.", (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail);
    }

    [Theory]
    [InlineData("status=lost", "Status")]
    [InlineData("status=1", "Status")]
    [InlineData("page=0", "Page")]
    public async Task History_UnsupportedOption_Returns400NamingIt(string query, string field)
    {
        var response = await _client.GetAsync($"/api/customers/{_customerId}/orders?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(field, (await response.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors.Keys);
    }

    // ---- helpers

    private async Task<PagedResult<OrderSummary>> HistoryAsync(string query) =>
        (await _client.GetFromJsonAsync<PagedResult<OrderSummary>>($"/api/customers/{_customerId}/orders?{query}", Json))!;

    private async Task<int> SignUpAsync() =>
        (await CreateAsync<CustomerDetails>("/api/customers",
            new { fullName = "Asha Rao", email = $"{Guid.NewGuid():N}@example.com", phone = "9876543210" })).Id;

    private async Task<int> AddDishAsync(string name, decimal price) =>
        (await CreateAsync<DishDetails>($"/api/restaurants/{_restaurantId}/dishes", new { name, price, category = "MainCourse" })).Id;

    private Task<OrderDetails> PlaceAsync(int customerId, params (int DishId, int Quantity)[] items) =>
        CreateAsync<OrderDetails>("/api/orders", new
        {
            customerId,
            restaurantId = _restaurantId,
            items = items.Select(item => new { dishId = item.DishId, quantity = item.Quantity })
        });

    private async Task<T> CreateAsync<T>(string url, object body)
    {
        var response = await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }
}
