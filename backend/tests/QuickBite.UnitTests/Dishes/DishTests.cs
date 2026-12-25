using QuickBite.Domain.Dishes;

namespace QuickBite.UnitTests.Dishes;

public class DishTests
{
    private static Dish Create(string name = "Paneer Tikka", string? description = null, decimal price = 250m) =>
        Dish.Create(restaurantId: 1, name, description, price, DishCategory.Starter, isVegetarian: true);

    [Fact]
    public void Create_StartsAvailable_AndTrimsText()
    {
        var dish = Create("  Paneer Tikka ", "  Smoky  ");

        Assert.True(dish.IsAvailable);
        Assert.True(dish.IsVegetarian);
        Assert.Equal((1, "Paneer Tikka", "Smoky", 250m, DishCategory.Starter),
            (dish.RestaurantId, dish.Name, dish.Description, dish.Price, dish.Category));
    }

    [Fact]
    public void Create_BlankDescription_IsStoredAsNone()
    {
        Assert.Null(Create(description: "   ").Description);
    }

    [Theory]
    [InlineData("0.01")]
    [InlineData("99.50")]
    [InlineData("10000")]
    public void Create_PriceWithinLimits_IsAccepted(string price)
    {
        Assert.Equal(decimal.Parse(price), Create(price: decimal.Parse(price)).Price);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("10000.01")]
    [InlineData("99.999")]
    public void Create_PriceOutsideLimits_IsRefused(string price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(price: decimal.Parse(price)));
    }

    [Fact]
    public void Create_NameOrDescriptionTooLong_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(name: new string('a', 101)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(description: new string('a', 501)));
    }

    [Fact]
    public void Edit_ReplacesTheDetails_ButNotAvailability()
    {
        var dish = Create();
        dish.MakeUnavailable();

        dish.Edit("Mango Lassi", "Chilled", 120.50m, DishCategory.Beverage, isVegetarian: false);

        Assert.Equal(("Mango Lassi", "Chilled", 120.50m, DishCategory.Beverage),
            (dish.Name, dish.Description, dish.Price, dish.Category));
        Assert.False(dish.IsVegetarian);
        Assert.False(dish.IsAvailable);
    }

    [Fact]
    public void Edit_Refused_ChangesNothing()
    {
        var dish = Create();

        Assert.Throws<ArgumentOutOfRangeException>(() => dish.Edit("New name", null, 0m, DishCategory.Dessert, false));

        Assert.Equal("Paneer Tikka", dish.Name);
    }

    [Fact]
    public void MakeUnavailableAndAvailable_SwitchTheDish()
    {
        var dish = Create();

        dish.MakeUnavailable();
        Assert.False(dish.IsAvailable);

        dish.MakeAvailable();
        Assert.True(dish.IsAvailable);
    }
}
