using Application.Orders.Models;
using Application.Orders.Queries;

namespace Application.Orders.GetOrder.GetOrderDetails;

public class GetOrderDetailsHandler (IOrderQueries queries)
{
    private readonly IOrderQueries _queries = queries;

    public async Task<OrderDetailsViewModel?> Handle(Guid id, CancellationToken ct)
    {
        return await _queries.GetByIdAsync(id, ct);
    }
}