using FoodDelivery.Api.Restaurants;
using FoodDelivery.Api.Menus;
namespace FoodDelivery.Api;

static class DevDataSeeder
{
    public static void Seed(AppDbContext db)
    {
        var demoRestaurants = new List<Restaurant>
        {
            new Restaurant
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Pizza hot",
                Cuisine = "Pizza",
                Address = "Malvern",
                IsOpen = true
            },
            new Restaurant
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Ryton Spice",
                Cuisine = "Indian",
                Address = "Ryton",
                IsOpen = true
            }
        };
        foreach (var restaurant in demoRestaurants)
        {
            if (db.Restaurants.Find(restaurant.Id) is null)

            {
                db.Restaurants.Add(restaurant);
            }
        }
        var demoMenuItems = new List<MenuItem>
        {
            new MenuItem
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                RestaurantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Margherita",
                Description = "Tomato, mozzarella, basil",
                Price = 9.50m
            },
            new MenuItem
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"),
                RestaurantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Garlic Bread",
                Description = "With mozzarella",
                Price = 4.00m
            },
            new MenuItem
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"),
                RestaurantId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Chicken Tikka Masala",
                Description = "Served with pilau rice",
                Price = 11.95m
            }
        };

        foreach (var menuItem in demoMenuItems)
        {
            if (db.MenuItems.Find(menuItem.Id) is null)
            {
                db.MenuItems.Add(menuItem);
            }
        }
        db.SaveChanges();
    }
}
