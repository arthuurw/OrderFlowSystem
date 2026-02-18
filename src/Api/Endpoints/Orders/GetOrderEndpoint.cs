using Api.Contracts.Orders;
using Application.Orders.GetOrder;

namespace Api.Endpoints.Orders;

public static class GetOrderEndpoint
{
    public static IEndpointRouteBuilder MapGetOrder(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/orders/{id:guid}", async (Guid id, GetOrderHandler handler, CancellationToken ct) =>
        {
            try
            {
                var order = await handler.Handle(new GetOrderQuery(id), ct);
                if (order is null) return Results.NotFound();

                return Results.Ok(new CreateOrderResponse(order.Id, order.CustomerName, order.TotalAmount, order.CreatedAt));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .WithTags("Orders")
        .WithName("GetOrder")
        .Produces<CreateOrderResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        return routes;
    }
}