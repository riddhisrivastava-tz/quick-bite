using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Common;
using QuickBite.Application.Customers;
using QuickBite.Application.Orders;

namespace QuickBite.Api.Customers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    /// <summary>US-09: sign up as a customer.</summary>
    [HttpPost]
    [ProducesResponseType<CustomerDetails>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SignUp(
        SignUpRequest request, [FromServices] SignUpHandler handler, CancellationToken cancellationToken)
    {
        var customer = await handler.HandleAsync(request.FullName, request.Email, request.Phone, cancellationToken);

        // No Location header: no story asks for an endpoint that fetches a customer.
        return StatusCode(StatusCodes.Status201Created, customer);
    }

    /// <summary>US-12: a customer's order history, newest first.</summary>
    [HttpGet("{id:int}/orders")]
    [ProducesResponseType<PagedResult<OrderSummary>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> OrderHistory(
        int id, [FromQuery] OrderHistoryQuery query, [FromServices] IOrderQueries orders, CancellationToken cancellationToken) =>
        Ok(await orders.BrowseHistoryAsync(id, query.ToSearch(), cancellationToken) ?? throw CustomerErrors.NotFound(id));
}
