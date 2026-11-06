using Microsoft.AspNetCore.Http.Features;

namespace FoodDelivery.Api.Orders;

class Order
{
    public Guid Id { get; private set; }
    public Guid RestaurantId { get; private set; }
    public OrderStatus Status { get; private set; }
   public decimal Total { get; private set; }
   public DateTime PlacedAt { get; private set; }
   public List<OrderItem> Items { get; private set; } = [];
   
   private Order()
       {
        
       }

       public Order(Guid restaurantId, List<OrderItem> items)
       {
           if (items.Count == 0)

           {
               throw new InvalidOperationException("An order must contain at least one item");
           }

           Id = Guid.NewGuid();
           RestaurantId = restaurantId;
           Items = items;
           Total = items.Sum(i => i.UnitPrice * i.Quantity);
           Status = OrderStatus.Placed;
           PlacedAt = DateTime.UtcNow;
       }

       public void Accept()
       {
           MoveTo(OrderStatus.Accepted, OrderStatus.Placed);
       }

       public void StartPreparing()
       {
           MoveTo(OrderStatus.Preparing, OrderStatus.Accepted);
       }

       public void MarkReady()
       {
           MoveTo(OrderStatus.ReadyForPickup, OrderStatus.Preparing);
       }

       public void MarkedPickedUp()
       {
           MoveTo(OrderStatus.PickedUp, OrderStatus.ReadyForPickup);
       }

       public void MarkDelivered()
       {
           MoveTo(OrderStatus.Delivered, OrderStatus.PickedUp);
       }

       public void Cancel()
       {
           if (Status != OrderStatus.Placed && Status != OrderStatus.Accepted)
           {
               throw new InvalidOperationException($"Cannot cancel a placed order that is {Status}");
           }

           Status = OrderStatus.Cancelled;
       }

       private void MoveTo(OrderStatus next, OrderStatus requiredCurrent)
       {
           if (Status != requiredCurrent)
           {
               throw new InvalidOperationException($"Cannot move an order from {Status} into {next}");
           }

           Status = next;
       }



}
    