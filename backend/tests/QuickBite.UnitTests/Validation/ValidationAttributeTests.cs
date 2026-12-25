using QuickBite.Api.Validation;

namespace QuickBite.UnitTests.Validation;

public class ValidationAttributeTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("name", true)]
    [InlineData("JOINEDAT", true)]
    [InlineData("city", false)]
    [InlineData("0", false)]
    public void OneOf_AcceptsOnlyTheListedWords(string? value, bool expected)
    {
        Assert.Equal(expected, new OneOfAttribute("name", "joinedAt").IsValid(value));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("250", true)]
    [InlineData("249.50", true)]
    [InlineData("249.500", true)]
    [InlineData("249.505", false)]
    public void WholePaise_RejectsMoreThanTwoDecimalPlaces(string? value, bool expected)
    {
        Assert.Equal(expected, new WholePaiseAttribute().IsValid(value is null ? null : decimal.Parse(value)));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("Café 24×7", true)]
    [InlineData("bad\0name", false)]
    public void NoNullCharacter_RejectsOnlyTheNullCharacter(string? value, bool expected)
    {
        Assert.Equal(expected, new NoNullCharacterAttribute().IsValid(value));
    }
}
