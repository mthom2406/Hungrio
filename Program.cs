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

restaurantsAPI.MapDelete("/{id:guid}", async (Guid id, RestaurantService service) =>
{
    if (!await service.DeleteAsync(id))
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

    if (!await service.UpdateAsync(id, request))
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});
app.Run();