using Basket.API.Domain.Aggregates;

namespace Basket.API.Infrastructure.Persistence;

/// <summary>
/// Redis'ten yüklenen sepetin audit alanlarını (CreatedAt, UpdatedAt) reflection ile geri yükler.
/// </summary>
public static class CustomerBasketAuditHelper
{
    public static void SetAuditFields(CustomerBasket basket, DateTime createdAt, DateTime updatedAt)
    {
        var t = basket.GetType();
        t.GetProperty(nameof(CustomerBasket.CreatedAt))?.SetValue(basket, createdAt);
        t.GetProperty(nameof(CustomerBasket.UpdatedAt))?.SetValue(basket, updatedAt);
    }
}
