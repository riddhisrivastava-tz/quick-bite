using QuickBite.Api.Common;
using QuickBite.Api.Validation;
using QuickBite.Application.Orders;
using QuickBite.Domain.Orders;

namespace QuickBite.Api.Customers;

public sealed class OrderHistoryQuery : PageQuery
{
    [OneOf(nameof(OrderStatus.Placed), nameof(OrderStatus.Preparing), nameof(OrderStatus.OutForDelivery),
        nameof(OrderStatus.Delivered), nameof(OrderStatus.Cancelled))]
    public string? Status { get; init; }

    public OrderHistorySearch ToSearch() =>
        new(Status is null ? null : Enum.Parse<OrderStatus>(Status, ignoreCase: true), Page, PageSize);
}
