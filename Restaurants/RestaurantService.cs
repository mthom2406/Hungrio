using FoodDelivery.Api;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Restaurants;

class RestaurantService
{
    private readonly AppDbContext _db;

    public RestaurantService(AppDbContext db)
    {
        _db = db;
    }


    public async Task<List<Restaurant>> GetAllAsync()
    {
        return await _db.Restaurants.ToListAsync();
    }


    public async Task<Restaurant?> GetByIdAsync(Guid id)
    {
        return await _db.Restaurants.FindAsync(id);
    }

    public async Task<Restaurant> CreateASync(CreateRestaurantRequest request)
    {
        var restaurant = new Restaurant
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Cuisine = request.Cuisine,
            Address = request.Address,
            IsOpen = request.IsOpen
        };

        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync();

        return restaurant;
    }

    public async Task<bool> UpdateAsync(Guid id, CreateRestaurantRequest request)
    {
        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
        {
            return false;
        }


        restaurant.Name = request.Name;
        restaurant.Cuisine = request.Cuisine;
        restaurant.Address = request.Address;
        restaurant.IsOpen = request.IsOpen;

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<DeleteRestaurantResult> DeleteAsync(Guid id) 
    {
        var restaurant = await _db.Restaurants.FindAsync(id);

        if (restaurant is null)
        {
            return DeleteRestaurantResult.NotFound;
        }
        
        var hasOrders = await _db.Orders.AnyAsync(o => o.RestaurantId == id);
        if (hasOrders)
        {
            return DeleteRestaurantResult.HasOrders;
        }

        _db.Restaurants.Remove(restaurant);
        await _db.SaveChangesAsync();
        return DeleteRestaurantResult.Deleted;
    }
}


