namespace Inventory.API.Application.DTOs;

/// <summary>
/// Ürün listesi ve detay API yanıtı — name düz string (value object değil).
/// </summary>
public record ProductDto(
    Guid Id,
    string Name,
    string? ImageKey,
    decimal UnitPrice,
    string Currency);
