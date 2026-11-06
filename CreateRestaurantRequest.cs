namespace FoodDelivery.Api.Restaurants;

record CreateRestaurantRequest(Guid Id, string Name, string Cuisine, string Address, bool IsOpen);
