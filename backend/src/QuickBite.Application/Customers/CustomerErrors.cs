using QuickBite.Domain.Common;

namespace QuickBite.Application.Customers;

public static class CustomerErrors
{
    public static NotFoundException NotFound(int id) => new($"Customer {id} was not found.");

    public static ConflictException EmailTaken() => new("A customer with this email address already exists.");
}
