namespace FoodDelivery.Api.Restaurants;

class Restaurant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Cuisine { get; set; } = "";
    public string Address { get; set; } = "";
    public bool IsOpen { get; set; }
}