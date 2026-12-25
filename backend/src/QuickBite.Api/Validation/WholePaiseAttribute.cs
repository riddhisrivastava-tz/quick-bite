using System.ComponentModel.DataAnnotations;

namespace QuickBite.Api.Validation;

/// <summary>Rejects amounts with more than 2 decimal places, instead of rounding them without saying so.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class WholePaiseAttribute() : ValidationAttribute("{0} can have at most 2 decimal places.")
{
    public override bool IsValid(object? value) => value is not decimal amount || amount == decimal.Round(amount, 2);
}
