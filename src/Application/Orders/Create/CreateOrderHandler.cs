using Domain.Orders;

namespace Application.Orders.Create;

public class CreateOrderHandler (IOrderRepository repository)
{
    private readonly IOrderRepository _repository = repository;

    public async Task<Order> Handle(CreateOrderCommand command, CancellationToken ct)
    {
        var order = new Order(command.CustomerName, command.TotalAmount);
        
        await _repository.SaveAsync(order, ct);

        return order;
    }
}