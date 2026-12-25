using QuickBite.Domain.Common;

namespace QuickBite.Domain.Customers;

public sealed class Customer
{
    public const int MaxFullNameLength = 100;
    public const int MaxEmailLength = 254;
    public const int PhoneLength = 10;

    private Customer(string fullName, string email, string phone, DateTimeOffset joinedAt)
    {
        FullName = fullName;
        Email = email;
        Phone = phone;
        JoinedAt = joinedAt;
    }

    /// <summary>Given by the database when the customer is first saved.</summary>
    public int Id { get; private set; }

    public string FullName { get; private set; }

    /// <summary>Always lower case, so the same address in another mix of cases is still the same address.</summary>
    public string Email { get; private set; }

    public string Phone { get; private set; }

    public DateTimeOffset JoinedAt { get; private set; }

    public static Customer SignUp(string fullName, string email, string phone, DateTimeOffset joinedAt) =>
        new(
            Guard.RequireText(fullName, MaxFullNameLength, nameof(fullName)),
            Guard.RequireText(email, MaxEmailLength, nameof(email)).ToLowerInvariant(),
            CheckPhone(phone),
            joinedAt);

    private static string CheckPhone(string phone)
    {
        var trimmed = Guard.RequireText(phone, PhoneLength, nameof(phone));
        return trimmed.Length == PhoneLength && trimmed.All(char.IsAsciiDigit)
            ? trimmed
            : throw new ArgumentException($"A phone number must be {PhoneLength} digits.", nameof(phone));
    }
}
