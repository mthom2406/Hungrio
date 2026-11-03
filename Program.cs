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
    new Restaurant(Guid.NewGuid(), "Pizza hot", "Pizza", "Malvern", true),
    new Restaurant(Guid.NewGuid(), "indian", "curry", "ryton", false)

};
app.MapGet("/restaurants", () => restaurants);
app.MapGet("/restaurants/{id}", (Guid id) =>
{
    var restaurant = restaurants.FirstOrDefault(r => r.Id == id);

    if (restaurant is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(restaurant);
});

app.MapPost("/restaurants", (CreateRestaurantRequest request) =>
{
    var restaurant = new Restaurant(
        Guid.NewGuid(),
        request.Name,
        request.Cuisine,
        request.Address,
        request.IsOpen);
    restaurants.Add(restaurant);
    return Results.Created($"/restaurants/{restaurant.Id}", restaurant);
}); 

app.MapDelete("/restaurants/{id}", (Guid id) =>
{
    var restaurant = restaurants.FirstOrDefault(r => r.Id == id);

    if (restaurant is null)
    {
        return Results.NotFound();
    }

    restaurants.Remove(restaurant);
    return Results.NoContent();
});

app.MapPut("/restaurants/{id}", (Guid id, CreateRestaurantRequest request) =>
{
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