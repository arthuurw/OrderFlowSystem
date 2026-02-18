namespace Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(
    string CustomerName,
    decimal TotalAmount
);