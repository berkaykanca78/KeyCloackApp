using Microsoft.EntityFrameworkCore;
using Ordering.API.Domain.Aggregates;
using Ordering.API.Domain.ValueObjects;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Audit;
using Shared.EntityFrameworkCore.Audit;

namespace Ordering.API.Infrastructure.Persistence;

public class OrderDbContext : DbContext
{
    private static readonly Type[] AuditableEntityTypes = { typeof(Order), typeof(Customer) };
    private readonly ICurrentUserService? _currentUserService;

    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    public OrderDbContext(DbContextOptions<OrderDbContext> options, ICurrentUserService currentUserService) : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (_currentUserService != null)
            this.EnrichWithAudit(_currentUserService, AuditableEntityTypes);
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OutboxMessage>(e =>
        {
            e.ToTable("OutboxMessages");
            e.HasKey(x => x.Id);
            e.Property(x => x.MessageType).HasMaxLength(500).IsRequired();
            e.Property(x => x.Payload).IsRequired();
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("Customers");
            e.HasKey(x => x.Id);
            e.Property(x => x.KeycloakSub).HasMaxLength(200).IsRequired();
            e.Property(x => x.FirstName)
                .HasConversion(v => v.Value, v => new CustomerName(v))
                .HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName)
                .HasConversion(v => v.Value, v => new CustomerName(v))
                .HasMaxLength(100).IsRequired();
            e.Property(x => x.Address).HasMaxLength(500);
            e.Property(x => x.CardLast4).HasMaxLength(4);
            e.Property(x => x.CreatedBy).HasMaxLength(200);
            e.Property(x => x.UpdatedBy).HasMaxLength(200);
            e.HasIndex(x => x.KeycloakSub).IsUnique();
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("Orders");
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity)
                .HasConversion(v => v.Value, v => new OrderQuantity(v));
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            e.Property(x => x.UpdatedBy).HasMaxLength(200);
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLogEntry>(e =>
        {
            e.ToTable("AuditLogEntries");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.EntityName).HasMaxLength(200).IsRequired();
            e.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
            e.Property(x => x.Action).HasMaxLength(20).IsRequired();
            e.Property(x => x.UserId).HasMaxLength(200);
            e.Property(x => x.UserName).HasMaxLength(200);
            e.Property(x => x.OldValues).HasMaxLength(-1);
            e.Property(x => x.NewValues).HasMaxLength(-1);
        });
    }
}
