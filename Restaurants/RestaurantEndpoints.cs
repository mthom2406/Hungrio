namespace FoodDelivery.Api.Restaurants;

static class RestaurantEndpoints
{
    public static void MapRestaurantEndpoints(this WebApplication app)
    {
        var restaurantsApi = app.MapGroup("/restaurants");
        restaurantsApi.MapGet("/", async (RestaurantService service) => await service.GetAllAsync());
        restaurantsApi.MapGet("/{id:guid}", async (Guid id, RestaurantService service) =>
        {
            var restaurant = await service.GetByIdAsync(id);

            if (restaurant is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(restaurant);
        });

        restaurantsApi.MapPost("/", async (CreateRestaurantRequest request, RestaurantService service) =>
        {
            var errors = RestaurantValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var restaurant = await service.CreateASync(request);
            return Results.Created($"/restaurants/{restaurant.Id}", restaurant);
        });

        restaurantsApi.MapDelete("/{id:guid}", async (Guid id, RestaurantService service) =>
        {
            var result = await service.DeleteAsync(id);

            return result switch
            {

                DeleteRestaurantResult.NotFound => Results.NotFound(),
                DeleteRestaurantResult.HasOrders => Results.Problem(
                    title: "Restaurant has orders",
                    detail: "Restaurant with orders cannot be deleted, Mark it as closed instead",
                    statusCode: StatusCodes.Status409Conflict),
                _ => Results.NoContent()
            };
            


        });

        restaurantsApi.MapPut("/{id:guid}",
            async (Guid id, CreateRestaurantRequest request, RestaurantService service) =>
            {
                var errors = RestaurantValidator.Validate(request);

                if (errors.Count > 0)
                {
                    return Results.ValidationProblem(errors);
                }

                if (!await service.UpdateAsync(id, request))
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            });
    }
}

