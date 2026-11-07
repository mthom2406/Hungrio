using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Orders;

class OrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<(Order?Order, string? Error)> PlaceAsync(PlaceOrderRequest request)
    {
        var restaurantsExists = await _db.Restaurants.AnyAsync(r => r.Id == request.RestaurantId);
        if (!restaurantsExists)
        {
            return (null, "That restaurant does not exist.");
        }

        var menuItemIds = request.Items.Select(line => line.MenuItemId).Distinct().ToList();
        var menuItems = await _db.MenuItems
            .Where(m => menuItemIds.Contains(m.Id))
            .ToListAsync();

        if (menuItems.Count != menuItemIds.Count)
        {
            return (null, "One or more menu items do not exist.");
        }

        if (menuItems.Any(m => m.RestaurantId != request.RestaurantId))
        {
            return (null, "All items must come from the same restaurant");
        }

        var unavailable = menuItems.FirstOrDefault(m => !m.IsAvailable);
        if (unavailable is not null)
        {
            return (null, $"{unavailable.Name} is currently unavailable");
        }

        var OrderItems = new List<OrderItem>();
        foreach (var line in request.Items)
        {
            var menuItem = menuItems.First(m => m.Id == line.MenuItemId);
            OrderItems.Add(new OrderItem(menuItem.Id, menuItem.Name, menuItem.Price, line.Quantity));
        }

        var order = new Order(request.RestaurantId, OrderItems);
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return (order, null);
    }

    public async Task<Order?> ChangeStatusAsync(Guid id, Action<Order> change)
    {
        var order = await GetByIdAsync(id);
        if (order is null)
        {
            return null;
        }

        change(order);
        await _db.SaveChangesAsync();


        return order;

    }
}