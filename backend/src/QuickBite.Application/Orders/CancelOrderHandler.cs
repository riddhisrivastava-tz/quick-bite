using Microsoft.Extensions.Logging;
using QuickBite.Application.Common;

namespace QuickBite.Application.Orders;

/// <summary>US-14 and US-16: a customer cancels an order the restaurant has not started on, and says why.</summary>
public sealed class CancelOrderHandler(
    IOrderRepository orders, IUnitOfWork unitOfWork, TimeProvider clock, ILogger<CancelOrderHandler> logger)
{
    public async Task<OrderStatusDetails> HandleAsync(int id, string reason, CancellationToken cancellationToken)
    {
        var order = await orders.FindAsync(id, cancellationToken) ?? throw OrderErrors.NotFound(id);
        var previous = order.Status;

        order.Cancel(reason, clock.GetUtcNowForStorage());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // The reason is the customer's own words, which can hold personal details, so it stays out of the log.
        logger.LogInformation(
            "Order {OrderId} status changed from {PreviousStatus} to {Status}", id, previous, order.Status);
        return OrderStatusDetails.Of(order);
    }
}
