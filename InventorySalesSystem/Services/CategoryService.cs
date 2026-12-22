using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task<bool> ToggleActiveAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
}

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public CategoryService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Category>> GetAllAsync() =>
        _db.Categories.Where(c => c.ShopId == CurrentShopId).OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        _db.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && c.ShopId == CurrentShopId);

    public async Task CreateAsync(Category category)
    {
        category.ShopId = CurrentShopId;
        category.IsActive = true;
        category.CreatedAt = DateTime.UtcNow;
        category.UpdatedAt = DateTime.UtcNow;
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        category.UpdatedAt = DateTime.UtcNow;
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var entity = await _db.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && c.ShopId == CurrentShopId);
        if (entity is null) return false;

        entity.IsActive = !entity.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var normalized = name.Trim();
        return await _db.Categories.AnyAsync(c =>
            c.ShopId == CurrentShopId &&
            c.Name == normalized && (!excludeId.HasValue || c.CategoryId != excludeId.Value));
    }
}
