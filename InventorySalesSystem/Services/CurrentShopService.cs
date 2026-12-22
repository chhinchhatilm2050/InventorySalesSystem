using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace InventorySalesSystem.Services;

public interface ICurrentShopService
{
    int? UserId { get; }
    int? ShopId { get; }
    string? Role { get; }
    bool IsDeveloperAdmin { get; }
    bool IsAuthenticated { get; }
}

public class CurrentShopService : ICurrentShopService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentShopService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public int? UserId
    {
        get
        {
            var value = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }
    }

    public int? ShopId
    {
        get
        {
            var value = User?.FindFirstValue("ShopId");
            return int.TryParse(value, out var id) ? id : null;
        }
    }

    public string? Role => User?.FindFirstValue(ClaimTypes.Role);

    public bool IsDeveloperAdmin => string.Equals(Role, "DeveloperAdmin", StringComparison.OrdinalIgnoreCase);
}
