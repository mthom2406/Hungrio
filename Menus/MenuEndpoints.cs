namespace FoodDelivery.Api.Menus;

static class MenuEndpoints
{
    public static void MapMenuEndpoints(this WebApplication app)
    {
        var menuApi = app.MapGroup("/restaurants/{restaurantId:guid}/menu-items");
        menuApi.MapGet("/", async (Guid restaurantId, MenuService service) =>
        {
            var items = await service.GetForRestaurantAsync(restaurantId);

            if (items is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(items);
        });

        menuApi.MapPost("/", async (Guid restaurantId, CreateMenuItemRequest request, MenuService service) =>
        {
            var errors = MenuItemValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var menuItem = await service.CreateAsync(restaurantId, request);

            if (menuItem is null)
            {
                return Results.NotFound();
            }

            return Results.Created($"/restaurants/{restaurantId}/menu-items/{menuItem.Id}", menuItem);
        });
    }
}

       
    
    
    
    
    
    
    
    

