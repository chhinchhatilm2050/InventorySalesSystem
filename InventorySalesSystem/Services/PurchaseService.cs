using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IPurchaseService
{
    Task<List<Purchase>> GetAllAsync(string? status = null);
    Task<Purchase?> GetByIdAsync(int id);
    Task<List<Supplier>> GetSuppliersAsync();
    Task<List<Warehouse>> GetWarehousesAsync();
    Task<List<Product>> GetProductsAsync();
    Task<(bool Success, string? Error, Purchase? Purchase)> CreateAsync(Purchase purchase, List<PurchaseDetail> details);
    Task<(bool Success, string? Error)> CompleteAsync(int purchaseId);
}

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public PurchaseService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Purchase>> GetAllAsync(string? status = null)
    {
        var query = _db.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.Warehouse)
            .Where(p => p.ShopId == CurrentShopId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(p => p.Status == status.Trim());
        }

        return query
            .OrderByDescending(p => p.PurchaseDate)
            .ThenByDescending(p => p.PurchaseId)
            .ToListAsync();
    }

    public Task<Purchase?> GetByIdAsync(int id) =>
        _db.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.Warehouse)
            .Include(p => p.PurchaseDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(p => p.PurchaseId == id && p.ShopId == CurrentShopId);

    public Task<List<Supplier>> GetSuppliersAsync() =>
        _db.Suppliers.Where(s => s.ShopId == CurrentShopId && s.IsActive).OrderBy(s => s.Name).ToListAsync();

    public Task<List<Warehouse>> GetWarehousesAsync() =>
        _db.Warehouses.Where(w => w.ShopId == CurrentShopId && w.IsActive).OrderBy(w => w.Name).ToListAsync();

    public Task<List<Product>> GetProductsAsync() =>
        _db.Products.Where(p => p.ShopId == CurrentShopId && p.IsActive).OrderBy(p => p.Name).ToListAsync();

    public async Task<(bool Success, string? Error, Purchase? Purchase)> CreateAsync(Purchase purchase, List<PurchaseDetail> details)
    {
        if (details.Count == 0)
        {
            return (false, "Add at least one product line.", null);
        }

        if (!await _db.Suppliers.AnyAsync(s => s.SupplierId == purchase.SupplierId && s.ShopId == CurrentShopId))
            return (false, "Supplier not found.", null);

        if (!await _db.Warehouses.AnyAsync(w => w.WarehouseId == purchase.WarehouseId && w.ShopId == CurrentShopId))
            return (false, "Warehouse not found.", null);

        var productIds = details.Select(d => d.ProductId).Distinct().ToList();
        var existingCount = await _db.Products.CountAsync(p => p.ShopId == CurrentShopId && productIds.Contains(p.ProductId));
        if (existingCount != productIds.Count)
            return (false, "One or more selected products are invalid.", null);

        foreach (var d in details)
        {
            if (d.Quantity <= 0) return (false, "Each line quantity must be at least 1.", null);
            if (d.UnitCost < 0) return (false, "Unit cost cannot be negative.", null);
            d.LineTotal = d.Quantity * d.UnitCost;
        }

        purchase.ShopId = CurrentShopId;
        purchase.Status = "Pending";
        purchase.TotalAmount = details.Sum(d => d.LineTotal);
        purchase.PurchaseDetails = details;

        _db.Purchases.Add(purchase);
        await _db.SaveChangesAsync();
        return (true, null, purchase);
    }

    public async Task<(bool Success, string? Error)> CompleteAsync(int purchaseId)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var purchase = await _db.Purchases
                .Include(p => p.PurchaseDetails)
                .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId && p.ShopId == CurrentShopId);

            if (purchase is null)
                return (false, "Purchase not found.");

            if (purchase.Status == "Completed")
                return (false, "Purchase is already completed.");

            if (purchase.Status == "Cancelled")
                return (false, "Cancelled purchases cannot be completed.");

            if (purchase.PurchaseDetails.Count == 0)
                return (false, "Purchase has no line items.");

            foreach (var line in purchase.PurchaseDetails)
            {
                var inventory = await _db.Inventories
                    .FirstOrDefaultAsync(i => i.ShopId == CurrentShopId && i.ProductId == line.ProductId && i.WarehouseId == purchase.WarehouseId);

                if (inventory is null)
                {
                    inventory = new Inventory
                    {
                        ShopId = CurrentShopId,
                        ProductId = line.ProductId,
                        WarehouseId = purchase.WarehouseId,
                        QuantityOnHand = 0,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _db.Inventories.Add(inventory);
                }

                inventory.QuantityOnHand += line.Quantity;
                inventory.UpdatedAt = DateTime.UtcNow;

                _db.InventoryMovements.Add(new InventoryMovement
                {
                    ShopId = CurrentShopId,
                    ProductId = line.ProductId,
                    WarehouseId = purchase.WarehouseId,
                    MovementType = "PURCHASE",
                    QuantityDelta = line.Quantity,
                    ReferenceType = "Purchase",
                    ReferenceId = purchase.PurchaseId,
                    Notes = $"Purchase #{purchase.PurchaseId} completed.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            purchase.Status = "Completed";
            purchase.TotalAmount = purchase.PurchaseDetails.Sum(d => d.LineTotal);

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
