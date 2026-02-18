namespace Domain.Orders;

public class Order
{
    public Guid Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;
    
    public DateTime OrderDate { get; set; }
    
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    private Order() { }

    public Order (string CustomerName, decimal TotalAmount)
    {
        if (string.IsNullOrWhiteSpace(CustomerName))
            throw new ArgumentException("Customer name is required.", nameof(CustomerName));

        if (TotalAmount < 0)
            throw new ArgumentException("Total must be greater than zero.", nameof(TotalAmount));

        Id = Guid.NewGuid();
        this.CustomerName = CustomerName;
        this.TotalAmount = TotalAmount;
        CreatedAt = DateTime.UtcNow;
    }
}