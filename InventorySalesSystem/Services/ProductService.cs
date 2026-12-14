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
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Supplier>> GetSuppliersAsync();
}

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db) => _db = db;

    public Task<List<Product>> GetAllAsync(int? categoryId = null, string? search = null)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .AsQueryable();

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
            .FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task CreateAsync(Product product)
    {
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
        var entity = await _db.Products.FindAsync(id);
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
            p.Sku == normalized && (!excludeId.HasValue || p.ProductId != excludeId.Value));
    }

    public Task<List<Category>> GetCategoriesAsync() =>
        _db.Categories.OrderBy(c => c.Name).ToListAsync();

    public Task<List<Supplier>> GetSuppliersAsync() =>
        _db.Suppliers.OrderBy(s => s.Name).ToListAsync();
}
