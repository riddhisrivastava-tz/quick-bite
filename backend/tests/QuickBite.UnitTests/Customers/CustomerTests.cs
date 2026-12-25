using QuickBite.Domain.Customers;

namespace QuickBite.UnitTests.Customers;

public class CustomerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void SignUp_TrimsText_LowersTheEmail_AndRecordsWhenTheyJoined()
    {
        var customer = Customer.SignUp("  Asha Rao ", " Asha.Rao@Example.COM ", " 9876543210 ", Now);

        Assert.Equal(("Asha Rao", "asha.rao@example.com", "9876543210", Now),
            (customer.FullName, customer.Email, customer.Phone, customer.JoinedAt));
    }

    [Theory]
    [InlineData("", "asha@example.com", "9876543210")]
    [InlineData("Asha", " ", "9876543210")]
    [InlineData("Asha", "asha@example.com", "")]
    [InlineData("Asha", "asha@example.com", "987654321")]
    [InlineData("Asha", "asha@example.com", "98765abcde")]
    public void SignUp_MissingOrMalformedDetails_AreRefused(string fullName, string email, string phone)
    {
        Assert.Throws<ArgumentException>(() => Customer.SignUp(fullName, email, phone, Now));
    }
}
