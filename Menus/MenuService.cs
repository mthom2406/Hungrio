using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Menus;

class MenuService
{
    private readonly AppDbContext _db;

    public MenuService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<MenuItem>?> GetForRestaurantAsync(Guid restaurantId)
    {
        var restaurantExists = await _db.Restaurants.AnyAsync(r => r.Id == restaurantId);

        if (!restaurantExists)
        {
            return null;
        }

        return await _db.MenuItems
            .Where(m => m.RestaurantId == restaurantId)
            .ToListAsync();
    }

    public async Task<MenuItem?> CreateAsync(Guid restaurantId, CreateMenuItemRequest request)
    {
        var restaurantExists = await _db.Restaurants.AnyAsync(r => r.Id == restaurantId);

        if (!restaurantExists)
        {
            return null;
        }

        var menuItem = new MenuItem
        {
            Id = Guid.NewGuid(),
            RestaurantId = restaurantId,
            Name = request.Name,
            Description = request.Description ?? "",
            Price = request.Price,
        };

        _db.MenuItems.Add(menuItem);
        await _db.SaveChangesAsync();

        return menuItem;
    }
}
        
    
    
    
