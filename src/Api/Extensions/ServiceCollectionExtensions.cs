using Application.Orders.CreateOrder;
using Application.Orders.GetOrder;
using Application.Orders.GetOrder.GetOrderDetails;
using Application.Orders.Queries;
using Domain.Orders;
using Infrastructure.Persistence;
using Infrastructure.Queries;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<CreateOrderHandler>();
        services.AddScoped<GetOrderHandler>();
        services.AddScoped<GetOrderDetailsHandler>();
        services.AddScoped<IOrderQueries, OrderQueries>();
        return services;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddScoped<IOrderRepository, OrderRepository>();
        
        return services;
    }
}