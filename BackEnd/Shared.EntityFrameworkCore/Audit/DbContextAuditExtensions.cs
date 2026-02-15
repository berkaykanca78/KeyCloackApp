using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Audit;

namespace Shared.EntityFrameworkCore.Audit;

/// <summary>
/// DbContext için audit (shadow property veya entity property) ve history (AuditLogEntry) ekler.
/// SaveChangesAsync öncesi çağrılmalı.
/// </summary>
public static class DbContextAuditExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private const string CreatedAt = "CreatedAt";
    private const string UpdatedAt = "UpdatedAt";
    private const string CreatedBy = "CreatedBy";
    private const string UpdatedBy = "UpdatedBy";

    /// <summary>
    /// Auditlenen entity tipleri için shadow/entity property'leri doldurur ve AuditLogEntry kayıtları ekler.
    /// DbContext'te DbSet&lt;AuditLogEntry&gt; ve OnModelCreating'de AuditLogEntry konfigürasyonu olmalı.
    /// </summary>
    public static void EnrichWithAudit(
        this DbContext context,
        ICurrentUserService userService,
        IEnumerable<Type> auditableEntityTypes)
    {
        var auditTypesSet = new HashSet<Type>(auditableEntityTypes);
        var now = DateTime.UtcNow;
        var userId = userService.UserId ?? "system";
        var userName = userService.UserName ?? "system";

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLogEntry)
                continue;
            if (!auditTypesSet.Contains(entry.Entity.GetType()))
                continue;

            switch (entry.State)
            {
                case EntityState.Added:
                    SetShadowProperty(entry, CreatedAt, now);
                    SetShadowProperty(entry, UpdatedAt, now);
                    SetShadowProperty(entry, CreatedBy, userId);
                    SetShadowProperty(entry, UpdatedBy, userId);
                    SetEntityAuditProperty(entry.Entity, CreatedAt, now);
                    SetEntityAuditProperty(entry.Entity, UpdatedAt, now);
                    SetEntityAuditProperty(entry.Entity, CreatedBy, userId);
                    SetEntityAuditProperty(entry.Entity, UpdatedBy, userId);
                    break;
                case EntityState.Modified:
                    SetShadowProperty(entry, UpdatedAt, now);
                    SetShadowProperty(entry, UpdatedBy, userId);
                    SetEntityAuditProperty(entry.Entity, UpdatedAt, now);
                    SetEntityAuditProperty(entry.Entity, UpdatedBy, userId);
                    break;
            }
        }

        var auditEntries = new List<AuditLogEntry>();
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLogEntry)
                continue;
            if (!auditTypesSet.Contains(entry.Entity.GetType()))
                continue;

            var entityName = entry.Metadata.ClrType.Name;
            var entityId = GetEntityId(entry);
            var action = entry.State switch
            {
                EntityState.Added => "Insert",
                EntityState.Modified => "Update",
                EntityState.Deleted => "Delete",
                _ => null
            };
            if (action == null)
                continue;

            string? oldValues = null;
            string? newValues = null;
            if (entry.State == EntityState.Modified)
            {
                oldValues = SerializeProperties(entry.OriginalValues);
                newValues = SerializeProperties(entry.CurrentValues);
            }
            else if (entry.State == EntityState.Deleted)
                oldValues = SerializeProperties(entry.OriginalValues);
            else if (entry.State == EntityState.Added)
                newValues = SerializeProperties(entry.CurrentValues);

            auditEntries.Add(new AuditLogEntry
            {
                EntityName = entityName,
                EntityId = entityId,
                Action = action,
                UserId = userId,
                UserName = userName,
                TimestampUtc = now,
                OldValues = oldValues,
                NewValues = newValues
            });
        }

        if (auditEntries.Count > 0)
            context.Set<AuditLogEntry>().AddRange(auditEntries);
    }

    private static void SetShadowProperty(EntityEntry entry, string propertyName, object value)
    {
        var prop = entry.Metadata.FindProperty(propertyName);
        if (prop != null && prop.IsShadowProperty())
            entry.Property(propertyName).CurrentValue = value;
    }

    /// <summary>
    /// Entity üzerinde audit property varsa (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy) reflection ile set eder.
    /// Private set desteklenir (reflection ile setter çağrılır).
    /// </summary>
    private static void SetEntityAuditProperty(object entity, string propertyName, object? value)
    {
        var type = entity.GetType();
        var prop = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (prop?.SetMethod == null)
            return;
        if (value == null && prop.PropertyType.IsValueType && Nullable.GetUnderlyingType(prop.PropertyType) == null)
            return;
        try
        {
            var targetType = prop.PropertyType;
            if (value != null && value.GetType() != targetType)
            {
                if (targetType == typeof(DateTime?) && value is DateTime dt)
                    value = (DateTime?)dt;
                else if (targetType == typeof(string))
                    value = value.ToString();
            }
            prop.SetValue(entity, value);
        }
        catch { /* skip if type mismatch */ }
    }

    private static string GetEntityId(EntityEntry entry)
    {
        var key = entry.Metadata.FindPrimaryKey();
        if (key == null)
            return entry.Entity.GetType().Name;
        var values = key.Properties.Select(p => entry.Property(p.Name).CurrentValue?.ToString() ?? "");
        return string.Join(",", values);
    }

    private static string? SerializeProperties(PropertyValues values)
    {
        if (values == null) return null;
        var dict = new ConcurrentDictionary<string, object?>();
        foreach (var prop in values.Properties)
        {
            var v = values[prop];
            if (v is DateTime d)
                dict[prop.Name] = d.ToString("O");
            else
                dict[prop.Name] = v;
        }
        return JsonSerializer.Serialize(dict, JsonOptions);
    }
}
