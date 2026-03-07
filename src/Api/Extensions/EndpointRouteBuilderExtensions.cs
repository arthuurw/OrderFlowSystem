using Api.Endpoints.Orders;

namespace Api.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapCreateOrder();
        app.MapGetOrder();
        app.MapGetOrderDetails();
        
        return app;
    }
}