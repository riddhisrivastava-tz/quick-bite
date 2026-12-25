using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Common;
using QuickBite.Application.Restaurants;

namespace QuickBite.IntegrationTests.Restaurants;

/// <summary>Each test uses its own city, so tests never see each other's restaurants.</summary>
[Collection(ApiCollection.Name)]
public class RestaurantsApiTests(QuickBiteApiFactory api)
{
    private readonly HttpClient _client = api.CreateClient();
    private readonly string _city = "City-" + Guid.NewGuid().ToString("N");

    // ---- US-01 Onboard a restaurant

    [Fact]
    public async Task Onboard_Valid_Returns201_AndLocationFetchesTheSameRestaurant()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);

        var response = await _client.PostAsJsonAsync("/api/restaurants", new { name = " Spice Hub ", city = _city });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<RestaurantDetails>();
        Assert.True(created!.Id > 0);
        Assert.Equal("Spice Hub", created.Name);
        Assert.Equal(_city, created.City);
        Assert.False(created.IsOpen);
        Assert.Equal(0, created.AvailableDishCount);
        Assert.InRange(created.JoinedAt, before, DateTimeOffset.UtcNow.AddSeconds(1));

        var fetched = await _client.GetFromJsonAsync<RestaurantDetails>(response.Headers.Location);
        Assert.Equal(created, fetched);
    }

    public static TheoryData<string?, string?, string> InvalidRestaurants => new()
    {
        { null, "Noida", "Name" },
        { "   ", "Noida", "Name" },
        { new string('a', 101), "Noida", "Name" },
        { "bad\0name", "Noida", "Name" },
        { "Spice Hub", null, "City" },
        { "Spice Hub", "", "City" },
        { "Spice Hub", new string('a', 101), "City" }
    };

    [Theory]
    [MemberData(nameof(InvalidRestaurants))]
    public async Task Onboard_Invalid_Returns400NamingTheField(string? name, string? city, string field)
    {
        var response = await _client.PostAsJsonAsync("/api/restaurants", new { name, city });

        await AssertInvalidAsync(response, field);
    }

    [Fact]
    public async Task Onboard_NameOfExactly100Characters_IsAccepted()
    {
        await OnboardAsync(new string('a', 100));
    }

    // ---- US-02 Browse restaurants

    [Fact]
    public async Task List_FiltersByCityInAnyCase_AndByOpen()
    {
        var open = await OnboardAsync("Open one", isOpen: true);
        var closed = await OnboardAsync("Closed one");

        var inCity = await ListAsync($"city={_city.ToUpperInvariant()}");
        Assert.Equal([closed.Id, open.Id], inCity.Items.Select(r => r.Id));

        var openInCity = await ListAsync($"city={_city}&isOpen=true");
        Assert.Equal([open.Id], openInCity.Items.Select(r => r.Id));

        var closedInCity = await ListAsync($"city={_city}&isOpen=false");
        Assert.Equal([closed.Id], closedInCity.Items.Select(r => r.Id));
    }

    [Theory]
    [InlineData("", "A,B,C")]
    [InlineData("&sortBy=name&sortDirection=desc", "C,B,A")]
    [InlineData("&sortBy=joinedAt", "B,C,A")]
    [InlineData("&sortBy=joinedAt&sortDirection=desc", "A,C,B")]
    public async Task List_SortsByNameOrDateJoined(string sort, string expected)
    {
        await OnboardAsync("B");
        await OnboardAsync("C");
        await OnboardAsync("A");

        var page = await ListAsync($"city={_city}{sort}");

        Assert.Equal(expected, string.Join(",", page.Items.Select(r => r.Name)));
    }

    [Theory]
    [InlineData("sortBy=city", "SortBy")]
    [InlineData("sortBy=0", "SortBy")]
    [InlineData("sortDirection=up", "SortDirection")]
    [InlineData("page=0", "Page")]
    [InlineData("pageSize=51", "PageSize")]
    [InlineData("isOpen=maybe", "IsOpen")]
    [InlineData("city=%00", "City")]
    public async Task List_UnsupportedOption_Returns400NamingIt(string query, string field)
    {
        await AssertInvalidAsync(await _client.GetAsync($"/api/restaurants?{query}"), field);
    }

    [Fact]
    public async Task List_ReturnsOnePageWithTotals()
    {
        foreach (var name in new[] { "A", "B", "C" })
        {
            await OnboardAsync(name);
        }

        var second = await ListAsync($"city={_city}&page=2&pageSize=2");

        Assert.Equal(["C"], second.Items.Select(r => r.Name));
        Assert.Equal((2, 2, 3, 2), (second.Page, second.PageSize, second.TotalCount, second.TotalPages));
    }

    [Fact]
    public async Task List_NoMatches_ReturnsAnEmptyPage()
    {
        var page = await ListAsync($"city={_city}");

        Assert.Empty(page.Items);
        Assert.Equal((0, 0), (page.TotalCount, page.TotalPages));
    }

    // ---- US-03 View a restaurant

    [Fact]
    public async Task Get_UnknownRestaurant_Returns404()
    {
        await AssertNotFoundAsync(await _client.GetAsync("/api/restaurants/999999"));
    }

    // ---- US-04 Open or close a restaurant

    [Fact]
    public async Task SetOpenStatus_OpensAndCloses_AndAClosedRestaurantIsStillListed()
    {
        var restaurant = await OnboardAsync("Spice Hub", isOpen: true);
        Assert.True((await GetAsync(restaurant.Id)).IsOpen);

        var response = await SetOpenAsync(restaurant.Id, new { isOpen = false });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False((await GetAsync(restaurant.Id)).IsOpen);
        Assert.Single((await ListAsync($"city={_city}")).Items);
    }

    [Fact]
    public async Task SetOpenStatus_ValueMissing_Returns400()
    {
        var restaurant = await OnboardAsync("Spice Hub");

        await AssertInvalidAsync(await SetOpenAsync(restaurant.Id, new { }), "IsOpen");
    }

    [Fact]
    public async Task SetOpenStatus_UnknownRestaurant_Returns404()
    {
        await AssertNotFoundAsync(await SetOpenAsync(999999, new { isOpen = true }));
    }

    // ---- helpers

    private async Task<RestaurantDetails> OnboardAsync(string name, bool isOpen = false)
    {
        var response = await _client.PostAsJsonAsync("/api/restaurants", new { name, city = _city });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var restaurant = (await response.Content.ReadFromJsonAsync<RestaurantDetails>())!;
        if (isOpen)
        {
            (await SetOpenAsync(restaurant.Id, new { isOpen = true })).EnsureSuccessStatusCode();
        }

        return restaurant;
    }

    private Task<HttpResponseMessage> SetOpenAsync(int id, object body) =>
        _client.PutAsJsonAsync($"/api/restaurants/{id}/open-status", body);

    private async Task<RestaurantDetails> GetAsync(int id) =>
        (await _client.GetFromJsonAsync<RestaurantDetails>($"/api/restaurants/{id}"))!;

    private async Task<PagedResult<RestaurantSummary>> ListAsync(string query) =>
        (await _client.GetFromJsonAsync<PagedResult<RestaurantSummary>>($"/api/restaurants?{query}"))!;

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
