using Microsoft.AspNetCore.Mvc;
using QuickBite.Domain.Orders;

namespace QuickBite.Api.Orders;

/// <summary>Lets the basket show the delivery fee before ordering. The fee charged is still worked out by the order.</summary>
[ApiController]
[Route("api/delivery-fee")]
public sealed class DeliveryFeeController(DeliveryFeePolicy delivery) : ControllerBase
{
    /// <summary>US-10: the delivery fee, and the subtotal from which delivery is free.</summary>
    [HttpGet]
    [ProducesResponseType<DeliveryFeeResponse>(StatusCodes.Status200OK)]
    public IActionResult Get() => Ok(new DeliveryFeeResponse(delivery.Fee, delivery.FreeFrom));
}

public sealed record DeliveryFeeResponse(decimal Fee, decimal FreeFrom);
