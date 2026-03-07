namespace Application.Orders.Details;

public sealed class OrderDetailsViewModel
{
    public Guid Id { get; init; }
    
    public string CustomerName { get; init; } = default!;
    
    public string TotalFormatted { get; init; } = default!;
    
    public string CreatedAtFormatted { get; init; } = default!;
    
    public string Status { get; init; } = default!;
}