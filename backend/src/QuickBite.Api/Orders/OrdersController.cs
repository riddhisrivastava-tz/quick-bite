using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QuickBite.Application.Orders;

namespace QuickBite.Api.Orders;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderQueries queries) : ControllerBase
{
    /// <summary>US-10: place an order.</summary>
    [HttpPost]
    [ProducesResponseType<OrderDetails>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Place(
        PlaceOrderRequest request, [FromServices] PlaceOrderHandler handler, CancellationToken cancellationToken)
    {
        var id = await handler.HandleAsync(
            request.CustomerId!.Value, request.RestaurantId!.Value, request.ToItems(), cancellationToken);

        return CreatedAtAction(nameof(Get), new { id }, await queries.FindAsync(id, cancellationToken));
    }

    /// <summary>US-11: view an order.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<OrderDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) =>
        Ok(await queries.FindAsync(id, cancellationToken) ?? throw OrderErrors.NotFound(id));

    /// <summary>US-13: move an order one step forward.</summary>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType<OrderStatusDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Move(
        int id, MoveOrderRequest request, [FromServices] MoveOrderHandler handler, CancellationToken cancellationToken) =>
        Ok(await handler.HandleAsync(id, request.ToStatus(), cancellationToken));

    /// <summary>US-14 and US-16: cancel an order that is still Placed, giving a reason.</summary>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType<OrderStatusDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(
        int id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CancelOrderRequest? request,
        [FromServices] CancelOrderHandler handler, CancellationToken cancellationToken)
    {
        // Before US-16 this was sent without a body. Without this check the answer would be a puzzling 415.
        if (request is null)
        {
            ModelState.AddModelError(nameof(CancelOrderRequest.Reason), "The Reason field is required.");
            return ValidationProblem();
        }

        return Ok(await handler.HandleAsync(id, request.Reason, cancellationToken));
    }
}
