namespace Application.Orders.Details;

public interface IOrderDetailsQueries
{
    Task<OrderDetailsViewModel?> GetByIdAsync(Guid id, CancellationToken ct);
}