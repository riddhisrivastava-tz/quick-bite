using Microsoft.AspNetCore.Mvc;
using QuickBite.Application.Customers;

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
}
