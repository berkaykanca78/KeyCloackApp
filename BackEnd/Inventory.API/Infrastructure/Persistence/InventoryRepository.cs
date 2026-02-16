using Microsoft.EntityFrameworkCore;
using Inventory.API.Domain.Aggregates;
using Inventory.API.Domain.Repositories;
using Shared.EntityFrameworkCore.Repositories;

namespace Inventory.API.Infrastructure.Persistence;

public class InventoryRepository : GenericRepository<InventoryItem, InventoryDbContext>, IInventoryRepository
{
    public InventoryRepository(InventoryDbContext context) : base(context) { }

    public override Task<InventoryItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.Include(i => i.Product).Include(i => i.Warehouse)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public override async Task<IReadOnlyList<InventoryItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // EF Core cannot translate OrderBy on value object (Name.Value) after Include/join; order in memory.
        var list = await Set.Include(i => i.Product).Include(i => i.Warehouse)
            .ToListAsync(cancellationToken);
        return list
            .OrderBy(i => i.Product!.Name.Value)
            .ThenBy(i => i.Warehouse!.Name.Value)
            .ToList();
    }

    public async Task<IReadOnlyList<InventoryItem>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        => await Set.Include(i => i.Product).Include(i => i.Warehouse)
            .Where(i => i.ProductId == productId)
            .OrderByDescending(i => i.Quantity.Value)
            .ToListAsync(cancellationToken);
}
