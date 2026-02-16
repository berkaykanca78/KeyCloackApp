namespace Inventory.API.Application.DTOs;

/// <summary>
/// Depo listesi ve detay API yanıtı — name düz string (value object değil).
/// </summary>
public record WarehouseDto(Guid Id, string Name, string? Code);
