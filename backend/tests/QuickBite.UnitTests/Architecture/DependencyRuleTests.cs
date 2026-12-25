using System.Reflection;

namespace QuickBite.UnitTests.Architecture;

/// <summary>Fails the build if someone makes an inner layer depend on an outer one.</summary>
public class DependencyRuleTests
{
    [Theory]
    [InlineData("QuickBite.Domain", new[] { "QuickBite.", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql" })]
    [InlineData("QuickBite.Application", new[] { "QuickBite.Infrastructure", "QuickBite.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Npgsql" })]
    [InlineData("QuickBite.Infrastructure", new[] { "QuickBite.Api" })]
    public void Layer_DoesNotDependOnOuterLayers(string layer, string[] forbidden)
    {
        var references = Assembly.Load(layer).GetReferencedAssemblies().Select(a => a.Name!);

        Assert.DoesNotContain(references, name => forbidden.Any(name.StartsWith));
    }
}
