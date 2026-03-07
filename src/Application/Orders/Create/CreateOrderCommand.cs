namespace Application.Orders.Create;

public sealed record CreateOrderCommand(
    string CustomerName,
    decimal TotalAmount
);