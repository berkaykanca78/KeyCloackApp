namespace Shared.Kernel.Audit;

/// <summary>
/// Yapılan işlemlerin history kaydı. Her API kendi veritabanında AuditLogEntries tablosunda tutar.
/// </summary>
public class AuditLogEntry
{
    public long Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // "Insert", "Update", "Delete"
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public DateTime TimestampUtc { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
}
