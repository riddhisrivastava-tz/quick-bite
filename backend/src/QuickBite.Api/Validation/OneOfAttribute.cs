using System.ComponentModel.DataAnnotations;

namespace QuickBite.Api.Validation;

/// <summary>Accepts only the listed words, in upper or lower case. Leaving the value out is allowed.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OneOfAttribute(params string[] allowed) : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is null || (value is string text && allowed.Contains(text, StringComparer.OrdinalIgnoreCase));

    public override string FormatErrorMessage(string name) =>
        ErrorMessage ?? $"{name} must be one of: {string.Join(", ", allowed)}.";
}
