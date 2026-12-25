using System.ComponentModel.DataAnnotations;
using QuickBite.Api.Common;
using QuickBite.Application.Common;

namespace QuickBite.UnitTests.Common;

public class PagingTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 1)]
    [InlineData(11, 2)]
    [InlineData(25, 3)]
    public void TotalPages_RoundsUp(int totalCount, int expectedPages)
    {
        var result = new PagedResult<int>([], Page: 1, PageSize: 10, totalCount);

        Assert.Equal(expectedPages, result.TotalPages);
    }

    [Fact]
    public void PageQuery_Defaults_AreFirstPageOfTen()
    {
        var query = new PageQuery();

        Assert.Equal(1, query.Page);
        Assert.Equal(10, query.PageSize);
        Assert.True(IsValid(query));
    }

    [Theory]
    [InlineData(0, 10, false)]
    [InlineData(-1, 10, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 51, false)]
    [InlineData(1, 1, true)]
    [InlineData(1, 50, true)]
    public void PageQuery_EnforcesLimits(int page, int pageSize, bool expected)
    {
        Assert.Equal(expected, IsValid(new PageQuery { Page = page, PageSize = pageSize }));
    }

    private static bool IsValid(PageQuery query) =>
        Validator.TryValidateObject(query, new ValidationContext(query), null, validateAllProperties: true);
}
