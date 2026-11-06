namespace FoodDelivery.Api.Restaurants;

static class RestaurantValidator
{
    static void CheckText(Dictionary<string, string[]> errors, string field, string? value, int maxLength)

    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = [$"{field} cannot be empty."];
        }
        else if (value.Length > maxLength)
        {
            errors[field] = [$"{field} must be  {maxLength} characters or fewer."];
        }
    }

    public static Dictionary<string, string[]> Validate(CreateRestaurantRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        CheckText(errors, "Name", request.Name, 50);
        CheckText(errors, "Cuisine", request.Cuisine, 50);
        CheckText(errors, "Address", request.Address, 50);

        return errors;
    }
}