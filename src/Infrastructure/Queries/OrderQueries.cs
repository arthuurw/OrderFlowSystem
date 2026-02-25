using Application.Orders.Models;
using Application.Orders.Queries;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Queries;

public class OrderQueries (AppDbContext context): IOrderQueries
{
    private readonly AppDbContext _context = context;

    public async Task<OrderDetailsViewModel?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OrderDetailsViewModel
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                TotalFormatted = o.TotalAmount.ToString("C"),
                CreatedAtFormatted = o.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                Status = "Created"
            })
            .FirstOrDefaultAsync(ct);
    }
}