using Microsoft.EntityFrameworkCore;
using Inventory.API.Domain.Aggregates;
using Inventory.API.Domain.Repositories;
using Shared.EntityFrameworkCore.Repositories;

namespace Inventory.API.Infrastructure.Persistence;

public class WarehouseRepository : GenericRepository<Warehouse, InventoryDbContext>, IWarehouseRepository
{
    public WarehouseRepository(InventoryDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // EF Core cannot translate OrderBy on value object (Name.Value); order in memory.
        var list = await Set.ToListAsync(cancellationToken);
        return list.OrderBy(w => w.Name.Value).ToList();
    }

    public async Task<bool> UpdateImageKeyAsync(Guid id, string imageKey, CancellationToken cancellationToken = default)
    {
        var count = await Set.Where(w => w.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.ImageKey, imageKey), cancellationToken);
        return count > 0;
    }
}
