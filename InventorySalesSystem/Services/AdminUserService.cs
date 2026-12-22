using InventorySalesSystem.Data;
using InventorySalesSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IAdminUserService
{
    Task<List<AdminUserListItemViewModel>> GetAllUsersAsync();
    Task<List<ShopUserViewModel>> GetUsersByShopAsync(int shopId);
}

public class AdminUserService : IAdminUserService
{
    private readonly AppDbContext _db;

    public AdminUserService(AppDbContext db) => _db = db;

    public async Task<List<AdminUserListItemViewModel>> GetAllUsersAsync() =>
        await _db.Users.AsNoTracking()
            .OrderBy(u => u.FullName)
            .Select(u => new AdminUserListItemViewModel
            {
                UserId = u.UserId,
                ShopId = u.ShopId,
                ShopName = u.Shop != null ? u.Shop.Name : "Platform",
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            }).ToListAsync();

    public async Task<List<ShopUserViewModel>> GetUsersByShopAsync(int shopId) =>
        await _db.Users.AsNoTracking().Where(u => u.ShopId == shopId)
            .OrderBy(u => u.FullName)
            .Select(u => new ShopUserViewModel
            {
                UserId = u.UserId,
                ShopId = u.ShopId!.Value,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            }).ToListAsync();
}
