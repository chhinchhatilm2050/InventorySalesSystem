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

    public InventoryMovementService(AppDbContext db) => _db = db;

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
            .AsQueryable();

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
        _db.Products.OrderBy(p => p.Name).ToListAsync();

    public Task<List<Warehouse>> GetWarehousesAsync() =>
        _db.Warehouses.OrderBy(w => w.Name).ToListAsync();

    public Task<List<string>> GetMovementTypesAsync() =>
        _db.InventoryMovements
            .Select(m => m.MovementType)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();
}
