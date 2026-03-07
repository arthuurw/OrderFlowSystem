using Domain.Common;
using Domain.Orders;

namespace Application.Orders.Get;

public class GetOrderHandler(IOrderRepository repository)
{
    private readonly IOrderRepository _repository = repository;

    public async Task<Order> Handle(GetOrderQuery query, CancellationToken ct = default)
    {
        var order = await _repository.GetByIdAsync(query.Id, ct);

        return order is null ? throw new NotFoundException($"Order {query.Id} not found.") : order;
    }
}