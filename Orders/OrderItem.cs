namespace FoodDelivery.Api.Orders;

class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid MenuItemId { get; private set; }
    public string Name { get; private set; } = "";
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }


    private OrderItem()

    {
    }

    public OrderItem(Guid menuItemId, string name, decimal unitPrice, int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be atleast 1");
        }

        Id = Guid.NewGuid();
        MenuItemId = menuItemId;
        Name = name;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}