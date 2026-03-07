using Domain.Common;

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
            throw new ValidationException("Customer name is required.");

        if (TotalAmount <= 0)
            throw new ValidationException("Total must be greater than zero.");

        Id = Guid.NewGuid();
        this.CustomerName = CustomerName;
        this.TotalAmount = TotalAmount;
        OrderDate = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
    }
}