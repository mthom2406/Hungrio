using FoodDelivery.Api.Orders;

namespace FoodDelivery.Api.Tests;

public class OrderTests
{
    private static Order CreateOrder()
    {
        var items = new List<OrderItem>
        {
            new OrderItem(Guid.NewGuid(), "Margherita", 9.50m, 2)
        };

        return new Order(Guid.NewGuid(), items);
    }

    [Fact]
    public void New_order_starts_as_placed()
    {
        var order = CreateOrder();

        Assert.Equal(OrderStatus.Placed, order.Status);
    }

    [Fact]
    public void New_order_ends_as_placed()
    {
        var order = CreateOrder();

        Assert.Equal(19.00m, order.Total);
    }

    [Fact]
    public void Total_is_unit_price_times_quantity()
    {
        var order = CreateOrder();

        Assert.Equal(19.00m, order.Total);
    }

    [Fact]
    public void Order_can_move_through_every_status_to_delivered()
    {
        var order = CreateOrder();

        order.Accept();
        order.StartPreparing();
        order.MarkReady();
        order.MarkPickedUp();
        order.MarkDelivered();

        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void Can_cancel_a_placed_order()
    {
        var order = CreateOrder();
        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cannot_cancel_once_a_preparing_order_has_started()
    {
        var order = CreateOrder();
        order.Accept();
        order.StartPreparing();

        Assert.Throws<InvalidOperationException>(() => order.Cancel());
    }

    [Fact]

    public void Order_item_rejects_a_quantity_of_zero()
    {
        Assert.Throws<InvalidOperationException>(() => 
            new OrderItem(Guid.NewGuid(), "Margherita", 9.50m, 0));
    }
    
    [Fact]
    public void Cannot_create_an_order_with_no_items()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new Order(Guid.NewGuid(), new List<OrderItem>()));
    }
    
    [Fact]
    public void Cannot_deliver_an_order_that_was_never_accepted()
    {
        var order = CreateOrder();
        Assert.Throws<InvalidOperationException>(() =>  order.MarkDelivered());
    }
}
    

