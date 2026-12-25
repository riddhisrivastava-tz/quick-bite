using QuickBite.Domain.Common;

namespace QuickBite.Application.Orders;

public static class OrderErrors
{
    public static NotFoundException NotFound(int id) => new($"Order {id} was not found.");

    public static ConflictException ChangedMeanwhile() =>
        new("Somebody else changed this order at the same moment. Look at it again, then retry.");
}
