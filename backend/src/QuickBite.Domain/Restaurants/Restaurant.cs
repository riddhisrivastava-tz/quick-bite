using QuickBite.Domain.Common;

namespace QuickBite.Domain.Restaurants;

public sealed class Restaurant
{
    public const int MaxNameLength = 100;
    public const int MaxCityLength = 100;

    private Restaurant(string name, string city, DateTimeOffset joinedAt)
    {
        Name = name;
        City = city;
        JoinedAt = joinedAt;
    }

    /// <summary>Given by the database when the restaurant is first saved.</summary>
    public int Id { get; private set; }

    public string Name { get; private set; }

    public string City { get; private set; }

    /// <summary>Whether the restaurant takes new orders. Orders already placed are not affected.</summary>
    public bool IsOpen { get; private set; }

    public DateTimeOffset JoinedAt { get; private set; }

    /// <summary>Adds a restaurant to QuickBite. It starts closed, until its manager opens it.</summary>
    public static Restaurant Onboard(string name, string city, DateTimeOffset joinedAt) =>
        new(Guard.RequireText(name, MaxNameLength, nameof(name)), Guard.RequireText(city, MaxCityLength, nameof(city)), joinedAt);

    public void Open() => IsOpen = true;

    public void Close() => IsOpen = false;
}
