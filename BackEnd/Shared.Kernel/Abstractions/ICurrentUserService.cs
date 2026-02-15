namespace Shared.Kernel.Abstractions;

/// <summary>
/// Mevcut HTTP isteğindeki kullanıcı kimliği (Keycloak sub veya preferred_username).
/// Audit ve history log için kullanılır.
/// </summary>
public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
}
