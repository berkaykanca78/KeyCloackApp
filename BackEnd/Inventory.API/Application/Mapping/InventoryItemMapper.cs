using Inventory.API.Application.DTOs;
using Inventory.API.Domain.Aggregates;

namespace Inventory.API.Application.Mapping;

/// <summary>
/// Entity → DTO dönüşümleri (value object'ler düz string/int olarak çıkar).
/// </summary>
public static class InventoryItemMapper
{
    public static InventoryItemDto ToDto(InventoryItem i)
    {
        var product = i.Product != null
            ? new ProductDto(i.Product.Id, i.Product.Name.Value, i.Product.ImageKey, i.Product.UnitPrice, i.Product.Currency)
            : null;
        var warehouse = i.Warehouse != null
            ? new WarehouseDto(i.Warehouse.Id, i.Warehouse.Name.Value, i.Warehouse.Code)
            : null;
        return new InventoryItemDto(i.Id, i.ProductId, i.WarehouseId, i.Quantity.Value, product, warehouse);
    }
}
