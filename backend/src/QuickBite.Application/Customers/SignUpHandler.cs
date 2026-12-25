using QuickBite.Application.Common;
using QuickBite.Domain.Customers;

namespace QuickBite.Application.Customers;

/// <summary>US-09: a customer signs up.</summary>
public sealed class SignUpHandler(ICustomerRepository customers, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<CustomerDetails> HandleAsync(
        string fullName, string email, string phone, CancellationToken cancellationToken)
    {
        var customer = Customer.SignUp(fullName, email, phone, clock.GetUtcNowForStorage());

        // Catches nearly every repeat. If two sign-ups arrive at the same moment, both can pass this check,
        // and then the unique index in the database refuses the second one.
        if (await customers.EmailExistsAsync(customer.Email, cancellationToken))
        {
            throw CustomerErrors.EmailTaken();
        }

        customers.Add(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CustomerDetails(customer.Id, customer.FullName, customer.Email, customer.Phone, customer.JoinedAt);
    }
}

public sealed record CustomerDetails(int Id, string FullName, string Email, string Phone, DateTimeOffset JoinedAt);
