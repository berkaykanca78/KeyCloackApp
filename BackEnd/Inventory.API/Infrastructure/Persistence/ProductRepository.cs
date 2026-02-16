using Microsoft.EntityFrameworkCore;
using Inventory.API.Domain.Aggregates;
using Inventory.API.Domain.Repositories;
using Shared.EntityFrameworkCore.Repositories;

namespace Inventory.API.Infrastructure.Persistence;

public class ProductRepository : GenericRepository<Product, InventoryDbContext>, IProductRepository
{
    public ProductRepository(InventoryDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // EF Core cannot translate OrderBy(p => p.Name.Value) on value object; load then sort in memory.
        var list = await Set.AsNoTracking().ToListAsync(cancellationToken);
        return list.OrderBy(p => p.Name.Value, StringComparer.Ordinal).ToList();
    }

    public async Task<bool> UpdateImageKeyAsync(Guid productId, string imageKey, CancellationToken cancellationToken = default)
    {
        var count = await Set.Where(p => p.Id == productId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.ImageKey, imageKey), cancellationToken);
        return count > 0;
    }
}
