using Domain.Orders;

namespace Application.Orders.CreateOrder;

public class CreateOrderHandler (IOrderRepository repository)
{
    private readonly IOrderRepository _repository = repository;

    public async Task<Order> Handle(CreateOrderCommand command)
    {
        var order = new Order(command.CustomerName, command.TotalAmount);
        
        await _repository.SaveAsync(order);

        return order;
    }
}