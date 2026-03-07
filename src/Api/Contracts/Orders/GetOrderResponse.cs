namespace Api.Contracts.Orders;

public sealed record GetOrderResponse(
    Guid Id,
    string CustomerName,
    decimal TotalAmount,
    DateTime CreatedAt
);
