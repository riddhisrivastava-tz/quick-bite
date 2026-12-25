using Microsoft.EntityFrameworkCore;
using QuickBite.Domain.Customers;
using QuickBite.Domain.Dishes;
using QuickBite.Domain.Restaurants;
using static QuickBite.Domain.Dishes.DishCategory;

namespace QuickBite.Infrastructure.Persistence;

/// <summary>Sample data for local development. Rows already in the database are never changed.</summary>
public static class SampleData
{
    /// <summary>
    /// Adds restaurants, menus and customers, each only if there are none yet. They are checked separately
    /// so that a database made by an earlier version gets the new samples without starting again.
    /// </summary>
    public static async Task AddMissingAsync(QuickBiteDbContext db, CancellationToken cancellationToken = default)
    {
        if (!await db.Restaurants.AnyAsync(cancellationToken))
        {
            db.Restaurants.AddRange(Restaurants());
            await db.SaveChangesAsync(cancellationToken);
        }

        if (!await db.Dishes.AnyAsync(cancellationToken))
        {
            var restaurantIds = await db.Restaurants.OrderBy(r => r.Id)
                .Select(r => new { r.Id, r.Name })
                .ToListAsync(cancellationToken);

            foreach (var (restaurantName, menu) in Menus)
            {
                if (restaurantIds.FirstOrDefault(r => r.Name == restaurantName) is { } restaurant)
                {
                    db.Dishes.AddRange(menu.Select(dish => dish.ToDish(restaurant.Id)));
                }
            }

            await db.SaveChangesAsync(cancellationToken);
        }

        if (!await db.Customers.AnyAsync(cancellationToken))
        {
            db.Customers.AddRange(
                Customer.SignUp("Asha Rao", "asha@example.com", "9876543210", JoinedOn(day: 10)),
                Customer.SignUp("Ravi Mehta", "ravi@example.com", "9812345678", JoinedOn(day: 11)),
                Customer.SignUp("Neha Singh", "neha@example.com", "9900112233", JoinedOn(day: 12)));
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static DateTimeOffset JoinedOn(int day) => new(2026, 1, day, 9, 0, 0, TimeSpan.Zero);

    private static Restaurant[] Restaurants() =>
    [
        CreateRestaurant("Spice Hub", "Noida", isOpen: true, joinedDay: 1),
        CreateRestaurant("Dosa Corner", "Bengaluru", isOpen: true, joinedDay: 2),
        CreateRestaurant("Biryani House", "Hyderabad", isOpen: true, joinedDay: 3),
        CreateRestaurant("Punjabi Tadka", "Noida", isOpen: true, joinedDay: 4),
        CreateRestaurant("Coastal Kitchen", "Bengaluru", isOpen: true, joinedDay: 5),
        CreateRestaurant("Midnight Rolls", "Noida", isOpen: false, joinedDay: 6)
    ];

    private static Restaurant CreateRestaurant(string name, string city, bool isOpen, int joinedDay)
    {
        var restaurant = Restaurant.Onboard(name, city, JoinedOn(joinedDay));
        if (isOpen)
        {
            restaurant.Open();
        }

        return restaurant;
    }

    private sealed record SampleDish(
        string Name, decimal Price, DishCategory Category, string? Description = null, bool IsAvailable = true, bool IsVegetarian = true)
    {
        public Dish ToDish(int restaurantId)
        {
            var dish = Dish.Create(restaurantId, Name, Description, Price, Category, IsVegetarian);
            if (!IsAvailable)
            {
                dish.MakeUnavailable();
            }

            return dish;
        }
    }

    private static readonly (string Restaurant, SampleDish[] Menu)[] Menus =
    [
        ("Spice Hub",
        [
            new("Paneer Tikka", 260m, Starter, "Chargrilled paneer and peppers with mint chutney"),
            new("Hara Bhara Kebab", 220m, Starter, "Spinach and pea patties, pan fried"),
            new("Paneer Butter Masala", 320m, MainCourse, "Paneer in a rich tomato and butter sauce"),
            new("Dal Makhani", 280m, MainCourse, "Black lentils simmered overnight"),
            new("Butter Naan", 55m, MainCourse),
            new("Gulab Jamun", 110m, Dessert, "Two pieces, served warm"),
            new("Sweet Lassi", 95m, Beverage),
            new("Mushroom Tikka", 240m, Starter, "Button mushrooms in a yoghurt marinade", IsAvailable: false)
        ]),
        ("Dosa Corner",
        [
            new("Medu Vada", 90m, Starter, "Two crisp lentil doughnuts with sambar"),
            new("Idli Sambar", 80m, Starter, "Three steamed rice cakes"),
            new("Masala Dosa", 140m, MainCourse, "Crisp dosa with spiced potato, sambar and three chutneys"),
            new("Ghee Podi Dosa", 160m, MainCourse, "Dusted with roasted lentil spice"),
            new("Rava Onion Dosa", 155m, MainCourse, IsAvailable: false),
            new("Kesari Bath", 85m, Dessert, "Saffron semolina with cashews"),
            new("Filter Coffee", 45m, Beverage)
        ]),
        ("Biryani House",
        [
            new("Chicken 65", 260m, Starter, "Fried chicken with curry leaves and chilli", IsVegetarian: false),
            new("Hyderabadi Chicken Biryani", 340m, MainCourse, "Slow cooked in a sealed pot, with raita and salan", IsVegetarian: false),
            new("Mutton Biryani", 449.50m, MainCourse, "Tender mutton with aged basmati", IsVegetarian: false),
            new("Vegetable Biryani", 260m, MainCourse),
            new("Mirchi ka Salan", 120m, MainCourse, "Green chillies in peanut and sesame gravy", IsAvailable: false),
            new("Double ka Meetha", 130m, Dessert, "Bread pudding with saffron milk"),
            new("Masala Chaas", 60m, Beverage, "Spiced buttermilk")
        ]),
        ("Punjabi Tadka",
        [
            new("Amritsari Kulcha", 150m, Starter, "Stuffed bread with chole"),
            new("Tandoori Chicken", 380m, Starter, "Half chicken from the clay oven", IsVegetarian: false),
            new("Butter Chicken", 390m, MainCourse, "Tandoori chicken in a creamy tomato sauce", IsVegetarian: false),
            new("Sarson da Saag", 270m, MainCourse, "Mustard greens with maize roti", IsAvailable: false),
            new("Rajma Chawal", 210m, MainCourse, "Kidney beans with steamed rice"),
            new("Phirni", 105m, Dessert, "Ground rice pudding set in clay"),
            new("Shikanji", 70m, Beverage, "Spiced lemonade")
        ]),
        ("Coastal Kitchen",
        [
            new("Prawn Koliwada", 360m, Starter, "Crisp fried prawns from the Mumbai docks", IsVegetarian: false),
            new("Tandoori Pomfret", 599m, Starter, "Whole fish, chargrilled", IsAvailable: false, IsVegetarian: false),
            new("Goan Fish Curry", 420m, MainCourse, "Kingfish in coconut and kokum", IsVegetarian: false),
            new("Malabar Prawn Curry", 460m, MainCourse, IsVegetarian: false),
            new("Neer Dosa", 90m, MainCourse, "Four soft rice crepes"),
            new("Bebinca", 180m, Dessert, "Layered Goan coconut cake", IsVegetarian: false),
            new("Sol Kadhi", 85m, Beverage, "Kokum and coconut milk")
        ]),
        ("Midnight Rolls",
        [
            new("Masala Fries", 120m, Starter),
            new("Paneer Kathi Roll", 170m, MainCourse, "Flaky paratha with spiced paneer and onions"),
            new("Double Egg Roll", 130m, MainCourse, IsVegetarian: false),
            new("Chicken Seekh Roll", 210m, MainCourse, "Seekh kebab with green chutney", IsVegetarian: false),
            new("Choco Lava Cake", 125m, Dessert, "With a melting centre", IsVegetarian: false),
            new("Cold Coffee", 110m, Beverage, IsAvailable: false)
        ])
    ];
}
