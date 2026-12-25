using Microsoft.Extensions.Logging;
using QuickBite.Application.Common;
using QuickBite.Domain.Orders;

namespace QuickBite.Application.Orders;

/// <summary>US-13: a restaurant manager moves an order one step forward.</summary>
public sealed class MoveOrderHandler(
    IOrderRepository orders, IUnitOfWork unitOfWork, TimeProvider clock, ILogger<MoveOrderHandler> logger)
{
    public async Task<OrderStatusDetails> HandleAsync(int id, OrderStatus next, CancellationToken cancellationToken)
    {
        var order = await orders.FindAsync(id, cancellationToken) ?? throw OrderErrors.NotFound(id);
        var previous = order.Status;

        order.MoveTo(next, clock.GetUtcNowForStorage());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Order {OrderId} status changed from {PreviousStatus} to {Status}", id, previous, order.Status);
        return OrderStatusDetails.Of(order);
    }
}
