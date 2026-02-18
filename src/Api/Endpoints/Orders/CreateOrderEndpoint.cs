using Api.Contracts.Orders;
using Application.Orders.CreateOrder;

namespace Api.Endpoints.Orders;

public static class CreateOrderEndpoint
{
    public static IEndpointRouteBuilder MapCreateOrder(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/orders", async (CreateOrderRequest request, CreateOrderHandler handler) =>
        {
            try
            {
                var command = new CreateOrderCommand(request.CustomerName, request.TotalAmount);
                var order = await handler.Handle(command);
                return Results.Created($"/orders/{order.Id}", new CreateOrderResponse(order.Id, order.CustomerName, order.TotalAmount, order.CreatedAt));

            }
            catch (ArgumentException ex)
            {
                return Results.Problem(
                    title: "Validation error",
                    detail: ex.Message,
                    statusCode: 400);
            }
        })
        .WithName("CreateOrder")
        .WithSummary("Creates a new order")
        .WithDescription("Creates a new order and persists it in the system")
        .Produces<CreateOrderResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        return routes;
    }
}