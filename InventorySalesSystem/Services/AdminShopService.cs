using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IAdminShopService
{
    Task<List<ShopViewModel>> GetShopsAsync();
    Task<ShopViewModel?> GetShopAsync(int id);
    Task<bool> CreateShopAsync(ShopViewModel model, ShopOwnerCreateViewModel? owner);
    Task<bool> UpdateShopAsync(ShopViewModel model);
    Task<bool> ToggleShopActiveAsync(int id);
    Task<List<ShopUserViewModel>> GetUsersAsync(int shopId);
    Task<(bool Success, string? Error)> CreateShopUserAsync(ShopUserViewModel model);
    Task<(bool Success, string? Error)> ToggleUserActiveAsync(int userId);
}

public class AdminShopService : IAdminShopService
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AdminShopService(AppDbContext db) => _db = db;

    public async Task<List<ShopViewModel>> GetShopsAsync() =>
        await _db.Shops.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new ShopViewModel
            {
                ShopId = s.ShopId,
                Name = s.Name,
                Phone = s.Phone,
                Address = s.Address,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                UserCount = s.Users.Count
            }).ToListAsync();

    public async Task<ShopViewModel?> GetShopAsync(int id) =>
        await _db.Shops.AsNoTracking().Where(s => s.ShopId == id)
            .Select(s => new ShopViewModel
            {
                ShopId = s.ShopId,
                Name = s.Name,
                Phone = s.Phone,
                Address = s.Address,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt
            }).FirstOrDefaultAsync();

    public async Task<bool> CreateShopAsync(ShopViewModel model, ShopOwnerCreateViewModel? owner)
    {
        if (await _db.Shops.AnyAsync(s => s.Name == model.Name.Trim()))
            return false;

        var hasOwner =
            !string.IsNullOrWhiteSpace(owner?.FullName) ||
            !string.IsNullOrWhiteSpace(owner?.Email) ||
            !string.IsNullOrWhiteSpace(owner?.Password);

        if (hasOwner && (
            string.IsNullOrWhiteSpace(owner!.FullName) ||
            string.IsNullOrWhiteSpace(owner.Email) ||
            string.IsNullOrWhiteSpace(owner.Password) ||
            owner.Password.Length < 6))
        {
            return false;
        }


        var shop = new Shop
        {
            Name = model.Name.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _db.Shops.Add(shop);
        await _db.SaveChangesAsync();

        if (hasOwner)
        {
            var normalizedEmail = owner!.Email!.Trim().ToLowerInvariant();
            if (!await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
            {
                var user = new User
                {
                    ShopId = shop.ShopId,
                    FullName = owner.FullName!.Trim(),
                    Email = normalizedEmail,
                    Role = "ShopOwner",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                user.PasswordHash = _passwordHasher.HashPassword(user, owner.Password!);
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }
        }

        return true;
    }

    public async Task<bool> UpdateShopAsync(ShopViewModel model)
    {
        var shop = await _db.Shops.FindAsync(model.ShopId);
        if (shop is null) return false;

        if (await _db.Shops.AnyAsync(s => s.Name == model.Name.Trim() && s.ShopId != model.ShopId))
            return false;

        shop.Name = model.Name.Trim();
        shop.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        shop.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
        shop.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleShopActiveAsync(int id)
    {
        var shop = await _db.Shops.FindAsync(id);
        if (shop is null) return false;

        shop.IsActive = !shop.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<ShopUserViewModel>> GetUsersAsync(int shopId) =>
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

    public async Task<(bool Success, string? Error)> CreateShopUserAsync(ShopUserViewModel model)
    {
        var shopExists = await _db.Shops.AnyAsync(s => s.ShopId == model.ShopId && s.IsActive);
        if (!shopExists) return (false, "Shop does not exist or is inactive.");

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
            return (false, "A user with this email already exists.");

        if (!IsAllowedRole(model.Role))
            return (false, "Invalid role.");

        var user = new User
        {
            ShopId = model.ShopId,
            FullName = model.FullName.Trim(),
            Email = normalizedEmail,
            Role = model.Role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password!);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ToggleUserActiveAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null || user.ShopId is null) return (false, "User not found.");

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    private static bool IsAllowedRole(string role) =>
        string.Equals(role, "ShopOwner", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase);
}
