namespace FoodDelivery.Api.Orders;

static class OrderEndPoints
{
    public static void MapOrderEndPoints(this WebApplication app)
    {
        var ordersApi = app.MapGroup("/orders");

        ordersApi.MapPost("/", async (PlaceOrderRequest request, OrderService service) =>
        {
            var errors = PlaceOrderValidator.Validate(request);

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var (order, error) = await service.PlaceAsync(request);

            if (order is null)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["Order"] = [error ?? "The order could not be placed"]
                });
            }

            return Results.Created($"/orders/{order.Id}", order);
        });



        ordersApi.MapGet("/{id:guid}", async (Guid id, OrderService service) =>
        {
            var order = await service.GetByIdAsync(id);
            if (order is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(order);
        });
        
        
        ordersApi.MapPost("/{id:guid}/accept", (Guid id, OrderService service) =>
            ChangeStatus(id, service, order => order.Accept()));
        ordersApi.MapPost("/{id:guid}/start-preparing", (Guid id, OrderService service) =>
            ChangeStatus(id, service, order => order.StartPreparing()));
        ordersApi.MapPost("/{id:guid}/ready", (Guid id, OrderService service) =>
            ChangeStatus(id, service, order => order.MarkReady()));
        ordersApi.MapPost("/{id:guid}/picked-up", (Guid id, OrderService service) =>
            ChangeStatus(id, service, order => order.MarkPickedUp()));
        ordersApi.MapPost("/{id:guid}/delivered", (Guid id, OrderService service) =>
            ChangeStatus(id, service, order => order.MarkDelivered()));
        ordersApi.MapPost("/{id:guid}/cancel", (Guid id, OrderService service) =>
            ChangeStatus(id, service, order => order.Cancel()));
    }

    private static async Task<IResult> ChangeStatus(Guid id, OrderService service, Action<Order> change)
    {
        try
        {
            var order = await service.ChangeStatusAsync(id, change);

            if (order is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(order);
        }
        catch (InvalidOperationException ex)
        {
            return Results.Problem(
                title: "Invalid status change.",
                detail: ex.Message,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}