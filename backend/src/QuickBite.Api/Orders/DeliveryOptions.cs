using System.ComponentModel.DataAnnotations;
using QuickBite.Api.Validation;
using QuickBite.Domain.Orders;

namespace QuickBite.Api.Orders;

/// <summary>
/// The "Delivery" section of appsettings.json. Checked when the API starts, so a missing
/// or mistyped setting stops it there instead of charging customers the wrong fee.
/// </summary>
public sealed class DeliveryOptions
{
    public const string Section = "Delivery";

    [Required, Range(0, 10_000), WholePaise]
    public decimal? Fee { get; init; }

    [Required, Range(0, 10_000_000), WholePaise]
    public decimal? FreeFrom { get; init; }

    public DeliveryFeePolicy ToPolicy() => new(Fee!.Value, FreeFrom!.Value);
}
