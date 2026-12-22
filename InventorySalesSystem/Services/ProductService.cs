using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync(int? categoryId = null, string? search = null);
    Task<Product?> GetByIdAsync(int id);
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task<bool> ToggleActiveAsync(int id);
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null);
    Task<bool> CategoryBelongsToShopAsync(int categoryId);
    Task<bool> SupplierBelongsToShopAsync(int supplierId);
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Supplier>> GetSuppliersAsync();
}

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public ProductService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Product>> GetAllAsync(int? categoryId = null, string? search = null)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => p.ShopId == CurrentShopId);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term));
        }

        return query.OrderBy(p => p.Name).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id) =>
        _db.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Inventories)
                .ThenInclude(i => i.Warehouse)
            .FirstOrDefaultAsync(p => p.ProductId == id && p.ShopId == CurrentShopId);

    public async Task CreateAsync(Product product)
    {
        product.ShopId = CurrentShopId;
        product.IsActive = true;
        product.CreatedAt = DateTime.UtcNow;
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        product.UpdatedAt = DateTime.UtcNow;
        if (_db.Entry(product).State == EntityState.Detached)
        {
            _db.Products.Update(product);
        }
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == id && p.ShopId == CurrentShopId);
        if (entity is null) return false;

        entity.IsActive = !entity.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SkuExistsAsync(string sku, int? excludeId = null)
    {
        var normalized = sku.Trim();
        return await _db.Products.AnyAsync(p =>
            p.ShopId == CurrentShopId &&
            p.Sku == normalized && (!excludeId.HasValue || p.ProductId != excludeId.Value));
    }

    public Task<bool> CategoryBelongsToShopAsync(int categoryId) =>
        _db.Categories.AnyAsync(c => c.CategoryId == categoryId && c.ShopId == CurrentShopId);

    public Task<bool> SupplierBelongsToShopAsync(int supplierId) =>
        _db.Suppliers.AnyAsync(s => s.SupplierId == supplierId && s.ShopId == CurrentShopId);

    public Task<List<Category>> GetCategoriesAsync() =>
        _db.Categories.Where(c => c.ShopId == CurrentShopId).OrderBy(c => c.Name).ToListAsync();

    public Task<List<Supplier>> GetSuppliersAsync() =>
        _db.Suppliers.Where(s => s.ShopId == CurrentShopId).OrderBy(s => s.Name).ToListAsync();
}
