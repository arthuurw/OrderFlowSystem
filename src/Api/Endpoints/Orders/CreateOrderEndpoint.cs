using Api.Contracts.Orders;
using Application.Orders.Create;

namespace Api.Endpoints.Orders;

public static class CreateOrderEndpoint
{
    public static IEndpointRouteBuilder MapCreateOrder(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/orders", async (CreateOrderRequest request, CreateOrderHandler handler, CancellationToken ct) =>
        {
            var command = new CreateOrderCommand(request.CustomerName, request.TotalAmount);
            var order = await handler.Handle(command, ct);
            return Results.Created($"/orders/{order.Id}", new CreateOrderResponse(order.Id, order.CustomerName, order.TotalAmount, order.CreatedAt));
        })
        .WithName("CreateOrder")
        .WithSummary("Creates a new order")
        .WithDescription("Creates a new order and persists it in the system")
        .WithTags("Orders")
        .Produces<CreateOrderResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status500InternalServerError);

        return routes;
    }
}