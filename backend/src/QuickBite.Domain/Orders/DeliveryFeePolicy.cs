namespace QuickBite.Domain.Orders;

/// <summary>Delivery costs <paramref name="Fee"/>, and is free once the dishes cost <paramref name="FreeFrom"/> or more.</summary>
public sealed record DeliveryFeePolicy(decimal Fee, decimal FreeFrom)
{
    public decimal FeeFor(decimal subtotal) => subtotal >= FreeFrom ? 0m : Fee;
}
