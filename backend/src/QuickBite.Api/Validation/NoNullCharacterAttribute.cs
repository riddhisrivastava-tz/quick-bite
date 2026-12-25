using System.ComponentModel.DataAnnotations;

namespace QuickBite.Api.Validation;

/// <summary>Rejects the null character, which PostgreSQL cannot store and would otherwise cause a 500.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NoNullCharacterAttribute() : ValidationAttribute("{0} contains a character that is not allowed.")
{
    public override bool IsValid(object? value) => value is not string text || !text.Contains('\0');
}
