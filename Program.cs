using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var restaurants = new List<Restaurant>
{
    new Restaurant(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Pizza hot", "Pizza", "Malvern", true),
    new Restaurant(Guid.Parse("22222222-2222-2222-2222-222222222222"), "indian", "curry", "ryton", false)

};
var restaurantsAPI = app.MapGroup("/restaurants");
restaurantsAPI.MapGet("/", () => restaurants);
restaurantsAPI.MapGet("/{id:guid}", (Guid id) =>
{
    var restaurant = restaurants.FirstOrDefault(r => r.Id == id);

    if (restaurant is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(restaurant);
});

restaurantsAPI.MapPost("/", (CreateRestaurantRequest request) =>
{
    var errors = RestaurantValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }
    var restaurant = new Restaurant(
        Guid.NewGuid(),
        request.Name,
        request.Cuisine,
        request.Address,
        request.IsOpen);
    restaurants.Add(restaurant);
    return Results.Created($"/restaurants/{restaurant.Id}", restaurant);
}); 

restaurantsAPI.MapDelete("/{id:guid}", (Guid id) =>
{
    var restaurant = restaurants.FirstOrDefault(r => r.Id == id);

    if (restaurant is null)
    {
        return Results.NotFound();
    }

    restaurants.Remove(restaurant);
    return Results.NoContent();
});

restaurantsAPI.MapPut("/{id:guid}", (Guid id, CreateRestaurantRequest request) =>
{
    var errors = RestaurantValidator.Validate(request);

    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }
    var index = restaurants.FindIndex(r => r.Id == id);

    if (index == -1)
    {
        return Results.NotFound();
    }

    restaurants[index] = new Restaurant(id,
        request.Name,
        request.Cuisine,
        request.Address,
        request.IsOpen);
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
