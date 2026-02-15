using System.Text.Json;
using Basket.API.Domain.Aggregates;
using Basket.API.Domain.Repositories;
using Basket.API.Infrastructure.Persistence.Dtos;
using StackExchange.Redis;

namespace Basket.API.Infrastructure.Persistence;

/// <summary>
/// Redis tabanlı sepet repository. DDD aggregate'ı Redis'te JSON olarak saklar.
/// </summary>
public class BasketRedisRepository : IBasketRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };
    private const string KeyPrefix = "basket:";
    private static readonly TimeSpan Ttl = TimeSpan.FromDays(30);

    private readonly IConnectionMultiplexer _redis;

    public BasketRedisRepository(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<CustomerBasket?> GetByBuyerIdAsync(string buyerId, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = KeyPrefix + buyerId;
        var value = await db.StringGetAsync(key);
        if (value.IsNullOrEmpty)
            return null;
        var dto = JsonSerializer.Deserialize<RedisBasketDto>(value.ToString(), JsonOptions);
        if (dto == null)
            return null;
        var basket = CustomerBasket.Create(dto.BuyerId);
        foreach (var i in dto.Items ?? [])
            basket.AddItem(i.ProductId, i.ProductName ?? i.ProductId, i.Quantity, i.InventoryItemId, i.UnitPrice, i.Currency);
        if (dto.CreatedAt.HasValue || dto.UpdatedAt.HasValue)
            CustomerBasketAuditHelper.SetAuditFields(basket, dto.CreatedAt ?? basket.CreatedAt, dto.UpdatedAt ?? basket.UpdatedAt);
        return basket;
    }

    public async Task SaveAsync(CustomerBasket basket, CancellationToken cancellationToken = default)
    {
        var dto = new RedisBasketDto
        {
            BuyerId = basket.BuyerId,
            CreatedAt = basket.CreatedAt,
            UpdatedAt = basket.UpdatedAt,
            Items = basket.Items.Select(i => new RedisBasketItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                InventoryItemId = i.InventoryItemId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Currency = i.Currency
            }).ToList()
        };
        var db = _redis.GetDatabase();
        var key = KeyPrefix + basket.BuyerId;
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        await db.StringSetAsync(key, json, Ttl);
    }

    public async Task<bool> DeleteAsync(string buyerId, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var key = KeyPrefix + buyerId;
        return await db.KeyDeleteAsync(key);
    }
}
