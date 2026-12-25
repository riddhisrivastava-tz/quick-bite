using System.ComponentModel.DataAnnotations;
using QuickBite.Api.Validation;
using QuickBite.Domain.Customers;

namespace QuickBite.Api.Customers;

public sealed class SignUpRequest
{
    [Required, StringLength(Customer.MaxFullNameLength), NoNullCharacter]
    public string FullName { get; init; } = "";

    // Stricter than [EmailAddress], which accepts "asha@gmail". Spaces around the address are trimmed later.
    [Required, StringLength(Customer.MaxEmailLength), NoNullCharacter]
    [RegularExpression(@"\s*[^@\s]+@[^@\s.]+(\.[^@\s.]+)+\s*", ErrorMessage = "Email must be a valid address, such as name@example.com.")]
    public string Email { get; init; } = "";

    // [0-9] and not \d, because \d also accepts digits from other scripts.
    [Required]
    [RegularExpression(@"\s*[0-9]{10}\s*", ErrorMessage = "Phone must be exactly 10 digits.")]
    public string Phone { get; init; } = "";
}
