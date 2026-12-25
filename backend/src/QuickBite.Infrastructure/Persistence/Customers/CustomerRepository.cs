using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Customers;
using QuickBite.Domain.Customers;

namespace QuickBite.Infrastructure.Persistence.Customers;

public sealed class CustomerRepository(QuickBiteDbContext db) : ICustomerRepository
{
    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        db.Customers.AnyAsync(c => c.Email == email, cancellationToken);

    public void Add(Customer customer) => db.Customers.Add(customer);
}
