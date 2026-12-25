using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Common;
using QuickBite.Application.Dishes;
using QuickBite.Application.Restaurants;
using QuickBite.Domain.Dishes;

namespace QuickBite.IntegrationTests.Dishes;

/// <summary>Each test adds its own restaurant, so tests never see each other's dishes.</summary>
[Collection(ApiCollection.Name)]
public class DishesApiTests(QuickBiteApiFactory api) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = api.CreateClient();
    private int _restaurantId;

    public async Task InitializeAsync() => _restaurantId = await AddRestaurantAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // ---- US-05 Add a dish

    [Fact]
    public async Task Add_Valid_Returns201_AvailableByDefault_AndShowsOnTheMenu()
    {
        var response = await PostAsync(new { name = " Paneer Tikka ", description = "Smoky", price = 249.50m, category = "starter" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("\"category\":\"Starter\"", await response.Content.ReadAsStringAsync());
        var dish = await response.Content.ReadFromJsonAsync<DishDetails>(Json);
        Assert.Equal(new DishDetails(dish!.Id, "Paneer Tikka", "Smoky", 249.50m, DishCategory.Starter, false, true), dish);
        Assert.Equal([dish], (await MenuAsync()).Items);
    }

    public static TheoryData<string?, string?, decimal?, string?, string> InvalidDishes => new()
    {
        { " ", null, 100m, "Starter", "Name" },
        { new string('a', 101), null, 100m, "Starter", "Name" },
        { "Dal", new string('a', 501), 100m, "Starter", "Description" },
        { "Dal", null, null, "Starter", "Price" },
        { "Dal", null, 0m, "Starter", "Price" },
        { "Dal", null, -5m, "Starter", "Price" },
        { "Dal", null, 10000.01m, "Starter", "Price" },
        { "Dal", null, 99.999m, "Starter", "Price" },
        { "Dal", null, 100m, null, "Category" },
        { "Dal", null, 100m, "Snack", "Category" },
        { "Dal", null, 100m, "1", "Category" }
    };

    [Theory]
    [MemberData(nameof(InvalidDishes))]
    public async Task AddAndEdit_Invalid_Return400NamingTheField(
        string? name, string? description, decimal? price, string? category, string field)
    {
        var body = new { name, description, price, category };
        var existing = await AddDishAsync("Existing");

        await AssertInvalidAsync(await PostAsync(body), field);
        await AssertInvalidAsync(await PutAsync(existing.Id, body), field);

        Assert.Equal([existing], (await MenuAsync()).Items);
    }

    [Fact]
    public async Task Add_AtTheLimits_IsAccepted()
    {
        var response = await PostAsync(new
        {
            name = new string('a', 100), description = new string('b', 500), price = 10000m, category = "MainCourse"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Add_UnknownRestaurant_Returns404()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/restaurants/999999/dishes", new { name = "Dal", price = 100m, category = "MainCourse" });

        await AssertNotFoundAsync(response);
    }

    // ---- US-06 Edit a dish

    [Fact]
    public async Task Edit_ReplacesTheDetails_AndKeepsAvailability()
    {
        var dish = await AddDishAsync("Dal", description: "Yellow lentils");
        await SetAvailabilityAsync(dish.Id, new { isAvailable = false });

        var response = await PutAsync(dish.Id, new { name = "Dal Makhani", price = 320.75m, category = "MainCourse" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(
            [new DishDetails(dish.Id, "Dal Makhani", null, 320.75m, DishCategory.MainCourse, false, false)],
            (await MenuAsync()).Items);
    }

    [Fact]
    public async Task EditOrSetAvailability_DishOfAnotherRestaurant_Returns404_AndChangesNothing()
    {
        var dish = await AddDishAsync("Dal");
        var otherRestaurant = await AddRestaurantAsync();
        var url = $"/api/restaurants/{otherRestaurant}/dishes/{dish.Id}";

        var edit = await _client.PutAsJsonAsync(url, new { name = "Hacked", price = 1m, category = "Starter" });
        var availability = await _client.PutAsJsonAsync($"{url}/availability", new { isAvailable = false });

        Assert.Equal(HttpStatusCode.NotFound, edit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, availability.StatusCode);
        Assert.Equal([dish], (await MenuAsync()).Items);
    }

    [Fact]
    public async Task EditOrSetAvailability_UnknownDish_Returns404()
    {
        await AssertNotFoundAsync(await PutAsync(999999, new { name = "Dal", price = 100m, category = "Starter" }));
        await AssertNotFoundAsync(await SetAvailabilityAsync(999999, new { isAvailable = true }));
    }

    // ---- US-07 Take a dish off sale

    [Fact]
    public async Task SetAvailability_SwitchesTheDish_AndTheRestaurantsAvailableCount()
    {
        var dish = await AddDishAsync("Dal");
        await AddDishAsync("Naan");
        Assert.Equal(2, await AvailableCountAsync());

        var response = await SetAvailabilityAsync(dish.Id, new { isAvailable = false });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(1, await AvailableCountAsync());
        Assert.False((await MenuAsync()).Items.Single(d => d.Id == dish.Id).IsAvailable);

        await SetAvailabilityAsync(dish.Id, new { isAvailable = true });
        Assert.Equal(2, await AvailableCountAsync());
    }

    [Fact]
    public async Task SetAvailability_ValueMissing_Returns400()
    {
        var dish = await AddDishAsync("Dal");

        await AssertInvalidAsync(await SetAvailabilityAsync(dish.Id, new { }), "IsAvailable");
    }

    // ---- US-08 Browse the menu

    [Theory]
    [InlineData("", "Curry,Lassi,Naan,Tikka")]
    [InlineData("category=maincourse", "Curry,Naan")]
    [InlineData("maxPrice=200", "Lassi,Naan,Tikka")]
    [InlineData("maxPrice=199.99", "Lassi,Naan")]
    [InlineData("availableOnly=true", "Curry,Lassi,Tikka")]
    [InlineData("category=MainCourse&maxPrice=200&availableOnly=true", "")]
    [InlineData("sortBy=name&sortDirection=desc", "Tikka,Naan,Lassi,Curry")]
    [InlineData("sortBy=price", "Naan,Lassi,Tikka,Curry")]
    [InlineData("sortBy=price&sortDirection=desc", "Curry,Tikka,Lassi,Naan")]
    public async Task Menu_FiltersAndSorts(string query, string expected)
    {
        await AddDishAsync("Tikka", 200m, "Starter");
        await AddDishAsync("Curry", 350m, "MainCourse");
        await AddDishAsync("Lassi", 90m, "Beverage");
        var naan = await AddDishAsync("Naan", 40m, "MainCourse");
        await SetAvailabilityAsync(naan.Id, new { isAvailable = false });

        Assert.Equal(expected, string.Join(",", (await MenuAsync(query)).Items.Select(d => d.Name)));
    }

    [Fact]
    public async Task Menu_ReturnsOnePageWithTotals_AndOnlyThisRestaurantsDishes()
    {
        foreach (var name in new[] { "A", "B", "C" })
        {
            await AddDishAsync(name);
        }

        var otherRestaurant = await AddRestaurantAsync();
        Assert.Empty((await MenuAsync(restaurantId: otherRestaurant)).Items);

        var second = await MenuAsync("page=2&pageSize=2");
        Assert.Equal(["C"], second.Items.Select(d => d.Name));
        Assert.Equal((2, 2, 3, 2), (second.Page, second.PageSize, second.TotalCount, second.TotalPages));
    }

    [Theory]
    [InlineData("sortBy=category", "SortBy")]
    [InlineData("sortDirection=up", "SortDirection")]
    [InlineData("category=snack", "Category")]
    [InlineData("maxPrice=-1", "MaxPrice")]
    [InlineData("maxPrice=cheap", "MaxPrice")]
    [InlineData("availableOnly=maybe", "AvailableOnly")]
    [InlineData("vegetarianOnly=maybe", "VegetarianOnly")]
    [InlineData("pageSize=51", "PageSize")]
    public async Task Menu_UnsupportedOption_Returns400NamingIt(string query, string field)
    {
        await AssertInvalidAsync(await _client.GetAsync($"/api/restaurants/{_restaurantId}/dishes?{query}"), field);
    }

    [Fact]
    public async Task Menu_UnknownRestaurant_Returns404()
    {
        await AssertNotFoundAsync(await _client.GetAsync("/api/restaurants/999999/dishes"));
    }

    // ---- US-15 Vegetarian dishes

    [Fact]
    public async Task Vegetarian_IsShownOnTheMenu_AndCanBeFilteredTogetherWithOtherFilters()
    {
        await PostAsync(new { name = "Dal", price = 100m, category = "MainCourse", isVegetarian = true });
        await PostAsync(new { name = "Lassi", price = 90m, category = "Beverage", isVegetarian = true });
        await PostAsync(new { name = "Biryani", price = 340m, category = "MainCourse", isVegetarian = false });
        await AddDishAsync("Not labelled");

        Assert.Equal(
            [("Biryani", false), ("Dal", true), ("Lassi", true), ("Not labelled", false)],
            (await MenuAsync()).Items.Select(d => (d.Name, d.IsVegetarian)));
        var vegetarian = await MenuAsync("vegetarianOnly=true");
        Assert.Equal(["Dal", "Lassi"], vegetarian.Items.Select(d => d.Name));
        Assert.Equal(2, vegetarian.TotalCount);
        Assert.Equal(["Dal"], (await MenuAsync("vegetarianOnly=true&category=MainCourse")).Items.Select(d => d.Name));
    }

    [Fact]
    public async Task Edit_ChangesTheVegetarianLabel_ButKeepsItWhenLeftOut()
    {
        var dish = await AddDishAsync("Dal");

        await PutAsync(dish.Id, new { name = "Dal", price = 100m, category = "MainCourse", isVegetarian = true });
        await PutAsync(dish.Id, new { name = "Dal", price = 120m, category = "MainCourse" });
        var afterPriceChange = Assert.Single((await MenuAsync()).Items);
        await PutAsync(dish.Id, new { name = "Dal", price = 120m, category = "MainCourse", isVegetarian = false });

        Assert.Equal((120m, true), (afterPriceChange.Price, afterPriceChange.IsVegetarian));
        Assert.False(Assert.Single((await MenuAsync()).Items).IsVegetarian);
    }

    // ---- helpers

    private async Task<int> AddRestaurantAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/restaurants", new { name = "Spice Hub", city = "Dish tests" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<RestaurantDetails>())!.Id;
    }

    private async Task<DishDetails> AddDishAsync(
        string name, decimal price = 100m, string category = "MainCourse", string? description = null)
    {
        var response = await PostAsync(new { name, description, price, category });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<DishDetails>(Json))!;
    }

    private Task<HttpResponseMessage> PostAsync(object body) =>
        _client.PostAsJsonAsync($"/api/restaurants/{_restaurantId}/dishes", body);

    private Task<HttpResponseMessage> PutAsync(int dishId, object body) =>
        _client.PutAsJsonAsync($"/api/restaurants/{_restaurantId}/dishes/{dishId}", body);

    private Task<HttpResponseMessage> SetAvailabilityAsync(int dishId, object body) =>
        _client.PutAsJsonAsync($"/api/restaurants/{_restaurantId}/dishes/{dishId}/availability", body);

    private async Task<PagedResult<DishDetails>> MenuAsync(string query = "", int? restaurantId = null) =>
        (await _client.GetFromJsonAsync<PagedResult<DishDetails>>(
            $"/api/restaurants/{restaurantId ?? _restaurantId}/dishes?{query}", Json))!;

    private async Task<int> AvailableCountAsync() =>
        (await _client.GetFromJsonAsync<RestaurantDetails>($"/api/restaurants/{_restaurantId}"))!.AvailableDishCount;

    private static async Task AssertInvalidAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains(field, problem!.Errors.Keys);
    }

    private static async Task AssertNotFoundAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("999999", problem!.Detail);
    }
}
