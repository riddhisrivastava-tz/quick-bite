using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using QuickBite.Domain.Common;

namespace QuickBite.IntegrationTests;

/// <summary>Exists only in the test project, so the error handler can be tested before any feature exists.</summary>
[ApiController]
[Route("test/errors")]
public sealed class ThrowingController : ControllerBase
{
    [HttpGet("{kind}")]
    public IActionResult Throw(string kind) => throw (kind switch
    {
        "not-found" => new NotFoundException("Restaurant 7 was not found."),
        "conflict" => new ConflictException("That email is already registered."),
        "business-rule" => new BusinessRuleException("The restaurant is closed."),
        _ => new InvalidOperationException("secret database detail")
    });
}

[Collection(ApiCollection.Name)]
public class ErrorHandlingTests(QuickBiteApiFactory api)
{
    private readonly HttpClient _client = api.CreateClient();

    [Theory]
    [InlineData("not-found", HttpStatusCode.NotFound, "Restaurant 7 was not found.")]
    [InlineData("conflict", HttpStatusCode.Conflict, "That email is already registered.")]
    [InlineData("business-rule", HttpStatusCode.UnprocessableEntity, "The restaurant is closed.")]
    public async Task DomainException_ReturnsItsStatusAndMessage(string kind, HttpStatusCode status, string detail)
    {
        var response = await _client.GetAsync($"/test/errors/{kind}");

        var problem = await ReadProblemAsync(response, status);
        Assert.Equal(detail, problem.Detail);
    }

    [Fact]
    public async Task UnexpectedException_Returns500WithoutLeakingDetails()
    {
        var response = await _client.GetAsync("/test/errors/unexpected");

        await ReadProblemAsync(response, HttpStatusCode.InternalServerError);
        Assert.DoesNotContain("secret", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task UnknownUrl_ReturnsProblemDetails()
    {
        var response = await _client.GetAsync("/api/nothing-here");

        await ReadProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CallerAskingForHtml_StillGetsAReadableError()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/test/errors/conflict");
        request.Headers.Add("Accept", "text/html");

        var response = await _client.SendAsync(request);

        await ReadProblemAsync(response, HttpStatusCode.Conflict);
    }

    private static async Task<ProblemDetails> ReadProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)expected, problem!.Status);
        return problem;
    }
}
