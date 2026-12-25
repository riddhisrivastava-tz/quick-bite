using System.ComponentModel.DataAnnotations;
using QuickBite.Api.Orders;

namespace QuickBite.UnitTests.Orders;

public class DeliveryOptionsTests
{
    [Theory]
    [InlineData("40", "500", true)]
    [InlineData("0", "0", true)]
    [InlineData(null, "500", false)]
    [InlineData("40", null, false)]
    [InlineData("-1", "500", false)]
    [InlineData("40.005", "500", false)]
    public void Settings_AreCheckedBeforeUse(string? fee, string? freeFrom, bool expected)
    {
        var options = new DeliveryOptions { Fee = Parse(fee), FreeFrom = Parse(freeFrom) };

        Assert.Equal(expected, Validator.TryValidateObject(options, new ValidationContext(options), null, true));
    }

    private static decimal? Parse(string? value) => value is null ? null : decimal.Parse(value);
}
