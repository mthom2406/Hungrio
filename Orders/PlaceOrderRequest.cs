namespace FoodDelivery.Api.Orders;

record PlaceOrderRequest(Guid RestaurantId, List<PlaceOrderLine> Items);
record PlaceOrderLine(Guid MenuItemId, int Quantity);
