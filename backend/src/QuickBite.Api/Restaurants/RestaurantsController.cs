using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Common;
using QuickBite.Application.Restaurants;

namespace QuickBite.Api.Restaurants;

[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantsController(IRestaurantQueries queries) : ControllerBase
{
    /// <summary>US-01: add a restaurant.</summary>
    [HttpPost]
    [ProducesResponseType<RestaurantDetails>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Onboard(
        OnboardRestaurantRequest request, [FromServices] OnboardRestaurantHandler handler, CancellationToken cancellationToken)
    {
        var restaurant = await handler.HandleAsync(request.Name, request.City, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = restaurant.Id }, restaurant);
    }

    /// <summary>US-02: browse restaurants.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<RestaurantSummary>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> List([FromQuery] RestaurantListQuery query, CancellationToken cancellationToken) =>
        Ok(await queries.SearchAsync(query.ToSearch(), cancellationToken));

    /// <summary>US-03: view one restaurant.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<RestaurantDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) =>
        Ok(await queries.FindAsync(id, cancellationToken) ?? throw RestaurantErrors.NotFound(id));

    /// <summary>US-04: open or close a restaurant.</summary>
    [HttpPut("{id:int}/open-status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetOpenStatus(
        int id, SetRestaurantOpenRequest request, [FromServices] SetRestaurantOpenHandler handler, CancellationToken cancellationToken)
    {
        await handler.HandleAsync(id, request.IsOpen!.Value, cancellationToken);
        return NoContent();
    }
}
