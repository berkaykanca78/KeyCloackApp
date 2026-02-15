namespace Basket.API.Infrastructure.Persistence.Dtos;

/// <summary>
/// Redis'te saklanan sepet JSON modeli.
/// </summary>
public class RedisBasketDto
{
    public string BuyerId { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<RedisBasketItemDto>? Items { get; set; }
}

public class RedisBasketItemDto
{
    public string ProductId { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public string? InventoryItemId { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? Currency { get; set; }
}
