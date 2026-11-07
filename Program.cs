using System.Reflection;
using FoodDelivery.Api;
using Microsoft.EntityFrameworkCore;
using FoodDelivery.Api.Restaurants;
using FoodDelivery.Api.Menus;
using System.Text.Json.Serialization;
using FoodDelivery.Api.Orders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<RestaurantService>();
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<OrderService>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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

app.MapRestaurantEndpoints();
app.MapMenuEndpoints();
app.MapOrderEndpoints();

app.Run();