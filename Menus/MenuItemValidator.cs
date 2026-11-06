namespace FoodDelivery.Api.Menus;

static class MenuItemValidator
{
    public static Dictionary<string, string[]> Validate(CreateMenuItemRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors["Name"] = ["Name cannot be empty."];
        }
        else if (request.Name.Length > 100)
        {
            errors["Name"] = ["Name cannot be more than 100 characters."];
        }

        if (request.Description?.Length > 500)
            {
                errors["Description"] = ["Description cannot be more than 500 characters."];
            }

            if (request.Price <= 0)
            {
                errors["Price"] = ["Price cannot be zero or negative."];
            }

            return errors;
        }

    }
    
    
