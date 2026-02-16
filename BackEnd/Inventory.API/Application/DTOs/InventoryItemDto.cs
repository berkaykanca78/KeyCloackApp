namespace Inventory.API.Application.DTOs;

/// <summary>
/// Stok kalemi API yanıtı — product/warehouse name ve quantity düz alanlar (value object değil).
/// </summary>
public record InventoryItemDto(
    Guid Id,
    Guid ProductId,
    Guid WarehouseId,
    int Quantity,
    ProductDto? Product,
    WarehouseDto? Warehouse);
