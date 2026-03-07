using Application.Orders.Details;

namespace Api.Endpoints.Orders;

public static class GetOrderDetailsEndpoint
{
    public static IEndpointRouteBuilder MapGetOrderDetails(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/orders/{id:guid}/details",
            static async (Guid id, GetOrderDetailsHandler handler, CancellationToken ct) =>
            {
                var result = await handler.Handle(id, ct);

                return Results.Ok(result);
            })
        .WithName("GetOrderDetails")
        .WithSummary("Gets projected order details")
        .WithDescription("Returns a presentation-ready order view model with formatted values, derived fields, and display-friendly data. Intended for UI or reporting scenarios.")
        .WithTags("Orders")
        .Produces<OrderDetailsViewModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
        
        return routes;
    }
}