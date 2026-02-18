namespace Api.Contracts.Orders;

public sealed record CreateOrderResponse(
    Guid Id,
    string CustomerName,
    decimal TotalAmount,
    DateTime CreatedAt
);