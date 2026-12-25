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
    [InlineData("Café 24×7", true)]
    [InlineData("bad\0name", false)]
    public void NoNullCharacter_RejectsOnlyTheNullCharacter(string? value, bool expected)
    {
        Assert.Equal(expected, new NoNullCharacterAttribute().IsValid(value));
    }
}
