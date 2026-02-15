using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Shared.Kernel.Abstractions;

namespace Inventory.API.Infrastructure.Services;

/// <summary>
/// Mevcut HTTP isteğindeki kullanıcıyı Keycloak claim'lerinden okur.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value
        ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    public string? UserName =>
        _httpContextAccessor.HttpContext?.User?.Identity?.Name
        ?? _httpContextAccessor.HttpContext?.User?.FindFirst("preferred_username")?.Value;
}
