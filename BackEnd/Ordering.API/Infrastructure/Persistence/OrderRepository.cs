using Microsoft.EntityFrameworkCore;
using Ordering.API.Domain.Aggregates;
using Ordering.API.Domain.Repositories;
using Shared.EntityFrameworkCore.Repositories;

namespace Ordering.API.Infrastructure.Persistence;

public class OrderRepository : GenericRepository<Order, OrderDbContext>, IOrderRepository
{
    public OrderRepository(OrderDbContext context) : base(context) { }

    public override Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(o => o.Customer).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public override async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Set.Include(o => o.Customer).OrderByDescending(o => o.CreatedAt).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Order>> GetByCreatedByAsync(string createdBy, CancellationToken cancellationToken = default)
        => await Set.Include(o => o.Customer)
            .Where(o => o.CreatedBy == createdBy)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
}
