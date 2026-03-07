using Domain.Common;

namespace Application.Orders.Details;

public class GetOrderDetailsHandler (IOrderDetailsQueries queries)
{
    private readonly IOrderDetailsQueries _queries = queries;

    public async Task<OrderDetailsViewModel> Handle(Guid id, CancellationToken ct)
    {
        var order = await _queries.GetByIdAsync(id, ct);

        return order is null ? throw new NotFoundException($"Order {id} not found.") : order;
    }
}