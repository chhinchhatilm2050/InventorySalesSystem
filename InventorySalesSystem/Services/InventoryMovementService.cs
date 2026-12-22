using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IInventoryMovementService
{
    Task<List<InventoryMovement>> GetAllAsync(
        int? productId = null,
        int? warehouseId = null,
        string? movementType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null);

    Task<List<Product>> GetProductsAsync();
    Task<List<Warehouse>> GetWarehousesAsync();
    Task<List<string>> GetMovementTypesAsync();
}

public class InventoryMovementService : IInventoryMovementService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public InventoryMovementService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<InventoryMovement>> GetAllAsync(
        int? productId = null,
        int? warehouseId = null,
        string? movementType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = _db.InventoryMovements
            .Include(m => m.Product)
            .Include(m => m.Warehouse)
            .Where(m => m.ShopId == CurrentShopId);

        if (productId.HasValue)
        {
            query = query.Where(m => m.ProductId == productId.Value);
        }

        if (warehouseId.HasValue)
        {
            query = query.Where(m => m.WarehouseId == warehouseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(movementType))
        {
            query = query.Where(m => m.MovementType == movementType.Trim());
        }

        if (fromDate.HasValue)
        {
            query = query.Where(m => m.CreatedAt >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            var exclusiveEnd = toDate.Value.Date.AddDays(1);
            query = query.Where(m => m.CreatedAt < exclusiveEnd);
        }

        return query
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.InventoryMovementId)
            .ToListAsync();
    }

    public Task<List<Product>> GetProductsAsync() =>
        _db.Products.Where(p => p.ShopId == CurrentShopId).OrderBy(p => p.Name).ToListAsync();

    public Task<List<Warehouse>> GetWarehousesAsync() =>
        _db.Warehouses.Where(w => w.ShopId == CurrentShopId).OrderBy(w => w.Name).ToListAsync();

    public Task<List<string>> GetMovementTypesAsync() =>
        _db.InventoryMovements
            .Where(m => m.ShopId == CurrentShopId)
            .Select(m => m.MovementType)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();
}
