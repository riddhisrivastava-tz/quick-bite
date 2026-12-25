using QuickBite.Domain.Restaurants;

namespace QuickBite.UnitTests.Restaurants;

public class RestaurantTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Onboard_StartsClosed_AndRecordsWhenItJoined()
    {
        var restaurant = Restaurant.Onboard("  Spice Hub ", " Noida ", Now);

        Assert.Equal("Spice Hub", restaurant.Name);
        Assert.Equal("Noida", restaurant.City);
        Assert.False(restaurant.IsOpen);
        Assert.Equal(Now, restaurant.JoinedAt);
    }

    [Fact]
    public void OpenAndClose_ChangeWhetherItTakesOrders()
    {
        var restaurant = Restaurant.Onboard("Spice Hub", "Noida", Now);

        restaurant.Open();
        Assert.True(restaurant.IsOpen);

        restaurant.Close();
        Assert.False(restaurant.IsOpen);
    }

    [Theory]
    [InlineData("", "Noida")]
    [InlineData("Spice Hub", "  ")]
    public void Onboard_BlankNameOrCity_IsRefused(string name, string city)
    {
        Assert.Throws<ArgumentException>(() => Restaurant.Onboard(name, city, Now));
    }

    [Fact]
    public void Onboard_NameOver100Characters_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Restaurant.Onboard(new string('a', 101), "Noida", Now));
    }
}
