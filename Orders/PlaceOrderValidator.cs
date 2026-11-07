namespace FoodDelivery.Api.Orders;

static class PlaceOrderValidator
{
    public static Dictionary<string, string[]> Validate(PlaceOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.RestaurantId == Guid.Empty)
        {
            errors["RestaurantId"] = ["RestaurantId cannot be empty."];
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            errors["Items"] = ["An order must have at least one item."];
        }
        else if (request.Items.Any(line => line.Quantity <= 1 || line.Quantity > 50))
        {
            errors["Items"] = ["Each item must be greater than 1 and less than 50 quantity."];
        }

        return errors;
    }
}

    
      
    
 