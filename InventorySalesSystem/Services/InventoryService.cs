using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IInventoryService
{
    Task<List<Inventory>> GetAllAsync(int? warehouseId = null, int? productId = null, bool lowStockOnly = false);
    Task<List<Warehouse>> GetWarehousesAsync();
    Task<List<Product>> GetProductsAsync();
    Task<(bool Success, string? Error)> AdjustStockAsync(int productId, int warehouseId, int quantityDelta, string? notes);
}

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public InventoryService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Inventory>> GetAllAsync(int? warehouseId = null, int? productId = null, bool lowStockOnly = false)
    {
        var query = _db.Inventories
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Where(i => i.ShopId == CurrentShopId);

        if (warehouseId.HasValue)
        {
            query = query.Where(i => i.WarehouseId == warehouseId.Value);
        }

        if (productId.HasValue)
        {
            query = query.Where(i => i.ProductId == productId.Value);
        }

        if (lowStockOnly)
        {
            query = query.Where(i => i.Product != null && i.QuantityOnHand <= i.Product.ReorderLevel);
        }

        return query
            .OrderBy(i => i.Product!.Name)
            .ThenBy(i => i.Warehouse!.Name)
            .ToListAsync();
    }

    public Task<List<Warehouse>> GetWarehousesAsync() =>
        _db.Warehouses.Where(w => w.ShopId == CurrentShopId).OrderBy(w => w.Name).ToListAsync();

    public Task<List<Product>> GetProductsAsync() =>
        _db.Products.Where(p => p.ShopId == CurrentShopId).OrderBy(p => p.Name).ToListAsync();

    public async Task<(bool Success, string? Error)> AdjustStockAsync(int productId, int warehouseId, int quantityDelta, string? notes)
    {
        if (quantityDelta == 0)
        {
            return (false, "Quantity change cannot be zero.");
        }

        var productExists = await _db.Products.AnyAsync(p => p.ProductId == productId && p.ShopId == CurrentShopId);
        if (!productExists) return (false, "Product not found.");

        var warehouseExists = await _db.Warehouses.AnyAsync(w => w.WarehouseId == warehouseId && w.ShopId == CurrentShopId);
        if (!warehouseExists) return (false, "Warehouse not found.");

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var inventory = await _db.Inventories
                .FirstOrDefaultAsync(i => i.ShopId == CurrentShopId && i.ProductId == productId && i.WarehouseId == warehouseId);

            if (inventory is null)
            {
                inventory = new Inventory
                {
                    ShopId = CurrentShopId,
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    QuantityOnHand = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Inventories.Add(inventory);
            }

            var newQty = inventory.QuantityOnHand + quantityDelta;
            if (newQty < 0)
            {
                await tx.RollbackAsync();
                return (false, $"Adjustment would make stock negative (current: {inventory.QuantityOnHand}, change: {quantityDelta}).");
            }

            inventory.QuantityOnHand = newQty;
            inventory.UpdatedAt = DateTime.UtcNow;

            _db.InventoryMovements.Add(new InventoryMovement
            {
                ShopId = CurrentShopId,
                ProductId = productId,
                WarehouseId = warehouseId,
                MovementType = "ADJUSTMENT",
                QuantityDelta = quantityDelta,
                ReferenceType = "Adjustment",
                ReferenceId = null,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
