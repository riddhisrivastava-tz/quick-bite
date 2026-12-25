using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Customers;

namespace QuickBite.IntegrationTests.Customers;

/// <summary>Each test uses its own email address, so tests never clash.</summary>
[Collection(ApiCollection.Name)]
public class CustomersApiTests(QuickBiteApiFactory api)
{
    private readonly HttpClient _client = api.CreateClient();
    private readonly string _name = "asha-" + Guid.NewGuid().ToString("N");

    [Fact]
    public async Task SignUp_Valid_Returns201WithTheCustomer()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);

        var response = await SignUpAsync($" {_name.ToUpperInvariant()}@Example.com ", " Asha Rao ", " 9876543210 ");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDetails>();
        Assert.True(customer!.Id > 0);
        Assert.Equal(("Asha Rao", $"{_name}@example.com", "9876543210"), (customer.FullName, customer.Email, customer.Phone));
        Assert.InRange(customer.JoinedAt, before, DateTimeOffset.UtcNow.AddSeconds(1));
    }

    public static TheoryData<string?, string?, string?, string> InvalidCustomers => new()
    {
        { null, "asha@example.com", "9876543210", "FullName" },
        { "  ", "asha@example.com", "9876543210", "FullName" },
        { new string('a', 101), "asha@example.com", "9876543210", "FullName" },
        { "bad\0name", "asha@example.com", "9876543210", "FullName" },
        { "Asha", null, "9876543210", "Email" },
        { "Asha", "asha", "9876543210", "Email" },
        { "Asha", "asha@example", "9876543210", "Email" },
        { "Asha", "asha rao@example.com", "9876543210", "Email" },
        { "Asha", "asha@@example.com", "9876543210", "Email" },
        { "Asha", "asha@example..com", "9876543210", "Email" },
        { "Asha", new string('a', 250) + "@example.com", "9876543210", "Email" },
        { "Asha", "asha@example.com", null, "Phone" },
        { "Asha", "asha@example.com", "987654321", "Phone" },
        { "Asha", "asha@example.com", "98765432101", "Phone" },
        { "Asha", "asha@example.com", "98765-4321", "Phone" },
        { "Asha", "asha@example.com", "९८७६५४३२१०", "Phone" }
    };

    [Theory]
    [MemberData(nameof(InvalidCustomers))]
    public async Task SignUp_Invalid_Returns400NamingTheField(string? fullName, string? email, string? phone, string field)
    {
        var response = await SignUpAsync(email, fullName, phone);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal([field], problem!.Errors.Keys);
    }

    [Fact]
    public async Task SignUp_SameEmailInAnotherCase_Returns409()
    {
        Assert.Equal(HttpStatusCode.Created, (await SignUpAsync($"{_name}@example.com")).StatusCode);

        var repeat = await SignUpAsync($"{_name.ToUpperInvariant()}@EXAMPLE.com", "Someone Else", "9123456780");

        await AssertEmailTakenAsync(repeat);
    }

    [Fact]
    public async Task SignUp_SameEmailAtTheSameMoment_OnlyOneSucceeds()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => SignUpAsync($"{_name}@example.com")));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        foreach (var refused in responses.Where(r => r.StatusCode != HttpStatusCode.Created))
        {
            await AssertEmailTakenAsync(refused);
        }
    }

    [Fact]
    public async Task SignUp_SamePhone_IsAllowed()
    {
        Assert.Equal(HttpStatusCode.Created, (await SignUpAsync($"{_name}@example.com")).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await SignUpAsync($"{_name}@example.org")).StatusCode);
    }

    private Task<HttpResponseMessage> SignUpAsync(
        string? email, string? fullName = "Asha Rao", string? phone = "9876543210") =>
        _client.PostAsJsonAsync("/api/customers", new { fullName, email, phone });

    private static async Task AssertEmailTakenAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("A customer with this email address already exists.", problem!.Detail);
    }
}
