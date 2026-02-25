using Application.Orders.Models;

namespace Application.Orders.Queries;

public interface IOrderQueries
{
    Task<OrderDetailsViewModel?> GetByIdAsync(Guid id, CancellationToken ct);
}