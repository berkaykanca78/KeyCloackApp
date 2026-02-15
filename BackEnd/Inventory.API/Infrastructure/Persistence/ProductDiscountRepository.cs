using Microsoft.EntityFrameworkCore;
using Inventory.API.Domain.Aggregates;
using Inventory.API.Domain.Repositories;
using Shared.EntityFrameworkCore.Repositories;

namespace Inventory.API.Infrastructure.Persistence;

public class ProductDiscountRepository : GenericRepository<ProductDiscount, InventoryDbContext>, IProductDiscountRepository
{
    public ProductDiscountRepository(InventoryDbContext context) : base(context) { }

    public async Task<ProductDiscount?> GetActiveByProductIdAsync(Guid productId, DateTime? asOf = null, CancellationToken cancellationToken = default)
    {
        var t = asOf ?? DateTime.UtcNow;
        if (t.Kind != DateTimeKind.Utc) t = t.ToUniversalTime();
        return await Set
            .Where(d => d.ProductId == productId && d.StartAt <= t && d.EndAt >= t)
            .OrderByDescending(d => d.DiscountPercent.Value)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductDiscount>> GetActiveByProductIdsAsync(IEnumerable<Guid> productIds, DateTime? asOf = null, CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToList();
        if (ids.Count == 0) return Array.Empty<ProductDiscount>();
        var t = asOf ?? DateTime.UtcNow;
        if (t.Kind != DateTimeKind.Utc) t = t.ToUniversalTime();
        return await Set
            .Where(d => ids.Contains(d.ProductId) && d.StartAt <= t && d.EndAt >= t)
            .ToListAsync(cancellationToken);
    }

    public new async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await base.SaveChangesAsync(cancellationToken);
}
