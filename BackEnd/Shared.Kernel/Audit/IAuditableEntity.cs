namespace Shared.Kernel.Audit;

/// <summary>
/// Entity üzerinde audit alanları (CreatedAt, CreatedBy, UpdatedAt, UpdatedBy) kullanıldığını belirtir.
/// Alanlar entity'de private set ile tanımlanır; SaveChanges sırasında EnrichWithAudit ile doldurulur.
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedAt { get; }
    DateTime? UpdatedAt { get; }
    string? CreatedBy { get; }
    string? UpdatedBy { get; }
}
