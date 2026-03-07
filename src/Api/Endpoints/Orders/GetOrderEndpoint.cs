using Api.Contracts.Orders;
using Application.Orders.Get;

namespace Api.Endpoints.Orders;

public static class GetOrderEndpoint
{
    public static IEndpointRouteBuilder MapGetOrder(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/orders/{id:guid}", static async (Guid id, GetOrderHandler handler, CancellationToken ct) =>
        {
            var order = await handler.Handle(new GetOrderQuery(id), ct);

            return Results.Ok(new GetOrderResponse(order.Id, order.CustomerName, order.TotalAmount, order.CreatedAt));
        })
        .WithName("GetOrder")
        .WithSummary("Gets raw order data")
        .WithDescription("Returns the base order entity without projections, formatting, or derived fields. Intended for internal or technical use.")
        .WithTags("Orders")
        .Produces<GetOrderResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        return routes;
    }
}