using System.Globalization;
using Application.Orders.Details;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Orders;

public class OrderQueries(AppDbContext context) : IOrderDetailsQueries
{
    private readonly AppDbContext _context = context;

    public async Task<OrderDetailsViewModel?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var raw = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new { o.Id, o.CustomerName, o.TotalAmount, o.CreatedAt })
            .FirstOrDefaultAsync(ct);

        if (raw is null)
            return null;

        return new OrderDetailsViewModel
        {
            Id = raw.Id,
            CustomerName = raw.CustomerName,
            TotalFormatted = raw.TotalAmount.ToString("N2", CultureInfo.InvariantCulture),
            CreatedAtFormatted = raw.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
            Status = "Created"
        };
    }
}
