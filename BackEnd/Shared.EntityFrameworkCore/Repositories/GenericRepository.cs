using Microsoft.EntityFrameworkCore;

namespace Shared.EntityFrameworkCore.Repositories;

/// <summary>
/// EF Core DbContext üzerinden genel CRUD. Id'nin Guid olduğu entity'ler için.
/// </summary>
public class GenericRepository<TEntity, TContext> : IGenericRepository<TEntity>
    where TEntity : class
    where TContext : DbContext
{
    protected readonly TContext Context;
    protected readonly DbSet<TEntity> Set;

    public GenericRepository(TContext context)
    {
        Context = context;
        Set = context.Set<TEntity>();
    }

    public virtual Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Set.FindAsync(new object[] { id }, cancellationToken).AsTask();

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Set.ToListAsync(cancellationToken);

    public virtual void Add(TEntity entity) => Set.Add(entity);
    public virtual void Update(TEntity entity) => Set.Update(entity);
    public virtual void Remove(TEntity entity) => Set.Remove(entity);

    public virtual Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => Context.SaveChangesAsync(cancellationToken);
}
