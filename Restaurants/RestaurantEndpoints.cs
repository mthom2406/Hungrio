namespace FoodDelivery.Api.Restaurants;

static class RestaurantEndpoints
{
    public static void MapRestaurantEndpoints(this WebApplication app)
    {
        var restaurantsAPI = app.MapGroup("/restaurants");
        restaurantsAPI.MapGet("/", async (RestaurantService service) => await service.GetAllASync());
        restaurantsAPI.MapGet("/{id:guid}", async (Guid id, RestaurantService service) =>
        {
            var restaurant = await service.GetByIdASync(id);

            if (restaurant is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(restaurant);
        });

        restaurantsAPI.MapPost("/", async (CreateRestaurantRequest request, RestaurantService service) =>
        {
            var errors = RestaurantValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var restaurant = await service.CreateASync(request);
            return Results.Created($"/restaurants/{restaurant.Id}", restaurant);
        });

        restaurantsAPI.MapDelete("/{id:guid}", async (Guid id, RestaurantService service) =>
        {
            if (!await service.DeleteAsync(id))
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        });

        restaurantsAPI.MapPut("/{id:guid}",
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

