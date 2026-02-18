using Domain.Orders;

namespace Application.Orders.GetOrder;

public class GetOrderHandler(IOrderRepository repository)
{
    private readonly IOrderRepository _repository = repository;

    public async Task<Order?> Handle(GetOrderQuery query, CancellationToken ct = default)
    {
        return await _repository.GetByIdAsync(query.Id, ct);
    }
}