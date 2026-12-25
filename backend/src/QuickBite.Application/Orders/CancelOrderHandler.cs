using Microsoft.Extensions.Logging;
using QuickBite.Application.Common;

namespace QuickBite.Application.Orders;

/// <summary>US-14: a customer cancels an order the restaurant has not started on.</summary>
public sealed class CancelOrderHandler(
    IOrderRepository orders, IUnitOfWork unitOfWork, TimeProvider clock, ILogger<CancelOrderHandler> logger)
{
    public async Task<OrderStatusDetails> HandleAsync(int id, CancellationToken cancellationToken)
    {
        var order = await orders.FindAsync(id, cancellationToken) ?? throw OrderErrors.NotFound(id);
        var previous = order.Status;

        order.Cancel(clock.GetUtcNowForStorage());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Order {OrderId} status changed from {PreviousStatus} to {Status}", id, previous, order.Status);
        return OrderStatusDetails.Of(order);
    }
}
