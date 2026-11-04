using System.Reflection;
using FoodDelivery.Api;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<RestaurantService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var restaurantsAPI = app.MapGroup("/restaurants");
restaurantsAPI.MapGet("/", (RestaurantService service) => service.GetAll());
restaurantsAPI.MapGet("/{id:guid}", (Guid id, RestaurantService service) =>
{
    var restaurant = service.GetById(id);

    if (restaurant is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(restaurant);
});

restaurantsAPI.MapPost("/", (CreateRestaurantRequest request, RestaurantService service) => 
{
    var errors = RestaurantValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }
    var restaurant = service.Create(request);
    return Results.Created($"/restaurants/{restaurant.Id}", restaurant);
}); 

restaurantsAPI.MapDelete("/{id:guid}", (Guid id, RestaurantService service) =>
{

    if (!service.Delete(id))
    {
        return Results.NotFound();
    }
    
    return Results.NoContent();
});

restaurantsAPI.MapPut("/{id:guid}", (Guid id, CreateRestaurantRequest request, RestaurantService service) =>
{
    var errors = RestaurantValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    if (!service.Update(id, request))
    {
        return Results.NotFound();
    }
    
    return Results.NoContent();
});


app.Run();

record Restaurant(Guid Id, string Name, string Cuisine, string Address, bool IsOpen);
record CreateRestaurantRequest(Guid Id, string Name, string Cuisine, string Address, bool IsOpen);


static class RestaurantValidator
{
    static void CheckText(Dictionary<string, string[]> errors, string field, string? value, int maxLength)

    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = [$"{field} cannot be empty."];
        }
        else if (value.Length > maxLength)
        {
            errors[field] = [$"{field} must be  {maxLength} characters or fewer."];
        }
    }

    public static Dictionary<string, string[]> Validate(CreateRestaurantRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        CheckText(errors, "Name", request.Name, 50);
        CheckText(errors, "Cuisine", request.Cuisine, 50);
        CheckText(errors, "Address", request.Address, 50);
        
        return errors;
    }
}


class RestaurantService
    {
        private readonly List<Restaurant> _restaurants =
        [
            new Restaurant(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Pizza hot", "Pizza", "Malvern", true),
            new Restaurant(Guid.Parse("22222222-2222-2222-2222-222222222222"), "indian", "curry", "ryton", false)
        ];

        public List<Restaurant> GetAll()
        {
            return _restaurants;
        }

        public Restaurant? GetById(Guid id)
        {
            return _restaurants.FirstOrDefault(r => r.Id == id);
        }

        public Restaurant Create(CreateRestaurantRequest request)
        {
            var restaurant = new Restaurant(
                Guid.NewGuid(),
                request.Name,
                request.Cuisine,
                request.Address,
                request.IsOpen);

            _restaurants.Add(restaurant);

            return restaurant;
        }

        public bool Update(Guid id, CreateRestaurantRequest request)
        {
            var index = _restaurants.FindIndex(r => r.Id == id);
            if (index == -1)
            {
                return false;
            }

            _restaurants[index] = new Restaurant(
                id,
                request.Name,
                request.Cuisine,
                request.Address,
                request.IsOpen);

            return true;
        }

        public bool Delete(Guid id)
        {
            var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);

            if (restaurant is null)
            {
                return false;
            }

            _restaurants.Remove(restaurant);
            return true;
        }
    }
