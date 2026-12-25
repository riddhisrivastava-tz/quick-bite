using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.Infrastructure.Persistence;

namespace QuickBite.IntegrationTests;

[Collection(ApiCollection.Name)]
public class PagingExtensionsTests(QuickBiteApiFactory api)
{
    [Theory]
    [InlineData(1, 1, 10)]
    [InlineData(3, 21, 5)]
    [InlineData(4, 0, 0)]
    [InlineData(int.MaxValue, 0, 0)]
    public async Task ToPagedResultAsync_ReturnsOnlyTheRequestedPage(int page, int firstItem, int itemCount)
    {
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>();
        var twentyFiveRows = db.Database
            .SqlQuery<int>($"SELECT generate_series(1, 25) AS \"Value\"")
            .OrderBy(number => number);

        var result = await twentyFiveRows.ToPagedResultAsync(page, pageSize: 10);

        Assert.Equal(Enumerable.Range(firstItem, itemCount), result.Items);
        Assert.Equal(page, result.Page);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
    }
}
