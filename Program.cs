using System.Reflection;
using FoodDelivery.Api;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.Api.Restaurants;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<RestaurantService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DevDataSeeder.Seed(db);
}

app.UseHttpsRedirection();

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

restaurantsAPI.MapDelete("/{id:guid}",  async (Guid id, RestaurantService service) =>
{

    if (! await service.DeleteAsync(id))
    {
        return Results.NotFound();
    }
    
    return Results.NoContent();
});

restaurantsAPI.MapPut("/{id:guid}", async (Guid id, CreateRestaurantRequest request, RestaurantService service) =>
{
    var errors = RestaurantValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    if (! await service.UpdateAsync(id, request))
    {
        return Results.NotFound();
    }
    
    return Results.NoContent();
});


app.Run();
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
        private readonly AppDbContext _db;
        public RestaurantService(AppDbContext db)
        {
            _db = db;
        }

        public List<Restaurant> GetAll()
        {
            return _db.Restaurants.ToList();
        }

        public async Task<List<Restaurant>> GetAllASync()
        {
            return await _db.Restaurants.ToListAsync();
        }


        public Restaurant? GetById(Guid id)
        {
            return _db.Restaurants.Find(id);
        }

        public async Task<Restaurant?> GetByIdASync(Guid id)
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
            restaurant.IsOpen =  request.IsOpen;
              
              await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var restaurant =  await _db.Restaurants.FindAsync(id);

            if (restaurant is null)
            {
                return false;
            }
            
            _db.Restaurants.Remove(restaurant);
            await _db.SaveChangesAsync();
            return true;
        }
    }
