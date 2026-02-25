using Application.Orders.GetOrder.GetOrderDetails;

namespace Api.Endpoints.Orders;

public static class GetOrderDetailsEndpoint
{
    public static IEndpointRouteBuilder MapGetOrderDetails(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/orders/{id:guid}/details",
            async (Guid id, GetOrderDetailsHandler handler, CancellationToken ct) =>
            {
                var result = await handler.Handle(id, ct);

                return result is null
                    ? Results.NotFound()
                    : Results.Ok(result);
            })
        .WithName("GetOrderDetails")
        .Produces(StatusCodes.Status404NotFound)
        .Produces<Application.Orders.Models.OrderDetailsViewModel>(200);

        return routes;
    }
}