using Microsoft.Extensions.DependencyInjection;
using QuickBite.Infrastructure;

namespace QuickBite.UnitTests.Infrastructure;

public class DependencyInjectionTests
{
    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void AddInfrastructure_NoConnectionString_SaysWhichSettingIsMissing(string? connectionString)
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => new ServiceCollection().AddInfrastructure(connectionString));

        Assert.Contains("ConnectionStrings:QuickBite", ex.Message);
    }
}
