using QuickBite.Domain.Customers;

namespace QuickBite.Application.Customers;

public interface ICustomerRepository
{
    /// <summary>Expects the email as <see cref="Customer.Email"/> stores it: trimmed and in lower case.</summary>
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

    void Add(Customer customer);
}
