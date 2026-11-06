using FoodDelivery.Api.Restaurants;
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
            }
        };
        foreach (var restaurant in demoRestaurants)
        {
            if (db.Restaurants.Find(restaurant.Id) is null)

            {
                db.Restaurants.Add(restaurant);
            }
        }
        db.SaveChanges();
    }
}
