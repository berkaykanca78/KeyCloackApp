using Microsoft.EntityFrameworkCore;
using Inventory.API.Domain.Aggregates;
using Inventory.API.Domain.ValueObjects;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Audit;
using Shared.EntityFrameworkCore.Audit;

namespace Inventory.API.Infrastructure.Persistence;

/// <summary>
/// Inventory veritabanı (PostgreSQL) — Product, Warehouse, InventoryItem. Audit ve history destekli.
/// </summary>
public class InventoryDbContext : DbContext
{
    private static readonly Type[] AuditableEntityTypes = { typeof(Product), typeof(ProductDiscount), typeof(Warehouse), typeof(InventoryItem) };
    private readonly ICurrentUserService? _currentUserService;

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options, ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<ProductDiscount> ProductDiscounts => Set<ProductDiscount>();
    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (_currentUserService != null)
            this.EnrichWithAudit(_currentUserService, AuditableEntityTypes);
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("Products");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name)
                .HasConversion(v => v.Value, v => new ProductName(v))
                .HasMaxLength(200).IsRequired();
            e.Property(x => x.ImageKey).HasMaxLength(500);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            e.AddAuditShadowProperties();
        });

        modelBuilder.Entity<ProductDiscount>(e =>
        {
            e.ToTable("ProductDiscounts");
            e.HasKey(x => x.Id);
            e.Property(x => x.DiscountPercent)
                .HasConversion(v => v.Value, v => new DiscountPercent(v))
                .HasPrecision(5, 2);
            e.Property(x => x.Name).HasMaxLength(200);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ProductId, x.StartAt, x.EndAt });
            e.AddAuditShadowProperties();
        });

        modelBuilder.Entity<Warehouse>(e =>
        {
            e.ToTable("Warehouses");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name)
                .HasConversion(v => v.Value, v => new Location(v))
                .HasMaxLength(100).IsRequired();
            e.Property(x => x.Code).HasMaxLength(20);
            e.Property(x => x.ImageKey).HasMaxLength(500);
            e.AddAuditShadowProperties();
        });

        modelBuilder.Entity<InventoryItem>(e =>
        {
            e.ToTable("InventoryItems");
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity)
                .HasConversion(v => v.Value, v => new StockQuantity(v));
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Warehouse).WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            e.AddAuditShadowProperties();
        });

        modelBuilder.Entity<AuditLogEntry>(e =>
        {
            e.ToTable("AuditLogEntries");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityByDefaultColumn();
            e.Property(x => x.EntityName).HasMaxLength(200).IsRequired();
            e.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
            e.Property(x => x.Action).HasMaxLength(20).IsRequired();
            e.Property(x => x.UserId).HasMaxLength(200);
            e.Property(x => x.UserName).HasMaxLength(200);
            e.Property(x => x.OldValues).HasColumnType("jsonb");
            e.Property(x => x.NewValues).HasColumnType("jsonb");
        });
    }
}
