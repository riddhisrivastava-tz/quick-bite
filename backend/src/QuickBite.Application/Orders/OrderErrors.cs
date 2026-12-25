using QuickBite.Domain.Common;

namespace QuickBite.Application.Orders;

public static class OrderErrors
{
    public static NotFoundException NotFound(int id) => new($"Order {id} was not found.");
}
