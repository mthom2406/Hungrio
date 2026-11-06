namespace FoodDelivery.Api.Orders;

enum OrderStatus
{
    Placed,
    Accepted,
    Preparing,
    ReadyForPickup,
    PickedUp,
    Delivered,
    Cancelled
}
