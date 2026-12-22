using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface ISupplierService
{
    Task<List<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(int id);
    Task CreateAsync(Supplier supplier);
    Task UpdateAsync(Supplier supplier);
    Task<bool> ToggleActiveAsync(int id);
}

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public SupplierService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Supplier>> GetAllAsync() =>
        _db.Suppliers.Where(s => s.ShopId == CurrentShopId).OrderBy(s => s.Name).ToListAsync();

    public Task<Supplier?> GetByIdAsync(int id) =>
        _db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == id && s.ShopId == CurrentShopId);

    public async Task CreateAsync(Supplier supplier)
    {
        supplier.ShopId = CurrentShopId;
        supplier.IsActive = true;
        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        _db.Suppliers.Update(supplier);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var entity = await _db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == id && s.ShopId == CurrentShopId);
        if (entity is null) return false;

        entity.IsActive = !entity.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }
}
