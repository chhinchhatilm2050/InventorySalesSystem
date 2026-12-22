using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IWarehouseService
{
    Task<List<Warehouse>> GetAllAsync();
    Task<Warehouse?> GetByIdAsync(int id);
    Task CreateAsync(Warehouse warehouse);
    Task UpdateAsync(Warehouse warehouse);
    Task<bool> ToggleActiveAsync(int id);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
}

public class WarehouseService : IWarehouseService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public WarehouseService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Warehouse>> GetAllAsync() =>
        _db.Warehouses.Where(w => w.ShopId == CurrentShopId).OrderBy(w => w.Code).ToListAsync();

    public Task<Warehouse?> GetByIdAsync(int id) =>
        _db.Warehouses.FirstOrDefaultAsync(w => w.WarehouseId == id && w.ShopId == CurrentShopId);

    public async Task CreateAsync(Warehouse warehouse)
    {
        warehouse.ShopId = CurrentShopId;
        warehouse.IsActive = true;
        _db.Warehouses.Add(warehouse);
        await _db.SaveChangesAsync();
    }
 
    public async Task UpdateAsync(Warehouse warehouse)
    {
        _db.Warehouses.Update(warehouse);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var entity = await _db.Warehouses.FirstOrDefaultAsync(w => w.WarehouseId == id && w.ShopId == CurrentShopId);
        if (entity is null) return false;

        entity.IsActive = !entity.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        var normalized = code.Trim();
        return await _db.Warehouses.AnyAsync(w =>
            w.ShopId == CurrentShopId &&
            w.Code == normalized && (!excludeId.HasValue || w.WarehouseId != excludeId.Value));
    }
}
