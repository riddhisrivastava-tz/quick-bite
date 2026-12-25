using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Common;
using QuickBite.Application.Dishes;
using QuickBite.Application.Restaurants;

namespace QuickBite.Api.Dishes;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/dishes")]
public sealed class DishesController(IMenuQueries queries) : ControllerBase
{
    /// <summary>US-05: add a dish to the menu.</summary>
    [HttpPost]
    [ProducesResponseType<DishDetails>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(
        int restaurantId, DishRequest request, [FromServices] AddDishHandler handler, CancellationToken cancellationToken)
    {
        var dish = await handler.HandleAsync(
            restaurantId, request.Name, request.Description, request.Price!.Value, request.ToCategory(),
            request.IsVegetarian ?? false, cancellationToken);

        // No Location header: no story asks for an endpoint that fetches a single dish.
        return StatusCode(StatusCodes.Status201Created, dish);
    }

    /// <summary>US-06: edit a dish.</summary>
    [HttpPut("{dishId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Edit(
        int restaurantId, int dishId, DishRequest request, [FromServices] EditDishHandler handler, CancellationToken cancellationToken)
    {
        await handler.HandleAsync(
            restaurantId, dishId, request.Name, request.Description, request.Price!.Value, request.ToCategory(),
            request.IsVegetarian, cancellationToken);
        return NoContent();
    }

    /// <summary>US-07: take a dish off sale, or put it back.</summary>
    [HttpPut("{dishId:int}/availability")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetAvailability(
        int restaurantId, int dishId, SetDishAvailabilityRequest request,
        [FromServices] SetDishAvailabilityHandler handler, CancellationToken cancellationToken)
    {
        await handler.HandleAsync(restaurantId, dishId, request.IsAvailable!.Value, cancellationToken);
        return NoContent();
    }

    /// <summary>US-08: browse a restaurant's menu.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<DishDetails>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Browse(
        int restaurantId, [FromQuery] MenuQuery query, CancellationToken cancellationToken) =>
        Ok(await queries.BrowseAsync(restaurantId, query.ToSearch(), cancellationToken)
            ?? throw RestaurantErrors.NotFound(restaurantId));
}
