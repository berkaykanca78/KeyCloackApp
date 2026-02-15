using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Shared.EntityFrameworkCore.Audit;

/// <summary>
/// Audit shadow property'leri (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy) entity'ye ekler.
/// OnModelCreating içinde kullanılır.
/// </summary>
public static class ModelBuilderAuditExtensions
{
    public static void AddAuditShadowProperties<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class
    {
        builder.Property<DateTime>("CreatedAt");
        builder.Property<DateTime>("UpdatedAt");
        builder.Property<string>("CreatedBy").HasMaxLength(200);
        builder.Property<string>("UpdatedBy").HasMaxLength(200);
    }
}
