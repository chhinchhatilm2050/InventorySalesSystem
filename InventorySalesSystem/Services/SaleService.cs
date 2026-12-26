using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface ISaleService
{
    Task<List<Sale>> GetAllAsync(string? status = null);
    Task<Sale?> GetByIdAsync(int id);
    Task<List<Customer>> GetCustomersAsync();
    Task<List<Warehouse>> GetWarehousesAsync();
    Task<List<Product>> GetProductsAsync();
    Task<(bool Success, string? Error, Sale? Sale)> CreateAsync(Sale sale, List<SaleDetail> details);
    Task<(bool Success, string? Error, Sale? Sale)> ConvertOrderToSaleAsync(int orderId, int warehouseId);
}

public class SaleService : ISaleService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public SaleService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Sale>> GetAllAsync(string? status = null)
    {
        var query = _db.Sales
            .Include(s => s.Customer)
            .Include(s => s.Warehouse)
            .Where(s => s.ShopId == CurrentShopId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalized = status.Trim();
            query = query.Where(s => s.Status == normalized);
        }

        return query
            .OrderByDescending(s => s.SaleDate)
            .ThenByDescending(s => s.SaleId)
            .ToListAsync();
    }

    public Task<Sale?> GetByIdAsync(int id) =>
        _db.Sales
            .Include(s => s.Customer)
            .Include(s => s.Order)
            .Include(s => s.Warehouse)
            .Include(s => s.SaleDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(s => s.SaleId == id && s.ShopId == CurrentShopId);

    public Task<List<Customer>> GetCustomersAsync() =>
        _db.Customers.Where(c => c.ShopId == CurrentShopId && c.IsActive).OrderBy(c => c.FullName).ToListAsync();

    public Task<List<Warehouse>> GetWarehousesAsync() =>
        _db.Warehouses.Where(w => w.ShopId == CurrentShopId && w.IsActive).OrderBy(w => w.Name).ToListAsync();

    public Task<List<Product>> GetProductsAsync() =>
        _db.Products.Where(p => p.ShopId == CurrentShopId && p.IsActive).OrderBy(p => p.Name).ToListAsync();

    public async Task<(bool Success, string? Error, Sale? Sale)> CreateAsync(Sale sale, List<SaleDetail> details)
    {
        if (details.Count == 0)
            return (false, "Add at least one product line.", null);

        if (!await _db.Warehouses.AnyAsync(w => w.WarehouseId == sale.WarehouseId && w.ShopId == CurrentShopId && w.IsActive))
            return (false, "Warehouse not found.", null);

        if (sale.CustomerId.HasValue &&
            !await _db.Customers.AnyAsync(c => c.CustomerId == sale.CustomerId.Value && c.ShopId == CurrentShopId && c.IsActive))
            return (false, "Customer not found.", null);

        if (sale.DiscountAmount < 0)
            return (false, "Discount cannot be negative.", null);

        foreach (var d in details)
        {
            if (d.Quantity <= 0) return (false, "Each line quantity must be at least 1.", null);
            if (d.UnitPrice < 0) return (false, "Unit price cannot be negative.", null);
            d.LineTotal = d.Quantity * d.UnitPrice;
        }

        var grossTotal = details.Sum(d => d.LineTotal);
        if (sale.DiscountAmount > grossTotal)
            return (false, "Discount cannot be greater than the sale total.", null);

        var productIds = details.Select(d => d.ProductId).Distinct().ToList();
        var existingCount = await _db.Products.CountAsync(p => p.ShopId == CurrentShopId && p.IsActive && productIds.Contains(p.ProductId));
        if (existingCount != productIds.Count)
            return (false, "One or more selected products are invalid.", null);

        sale.ShopId = CurrentShopId;
        sale.Status = "Completed";
        sale.TotalAmount = grossTotal - sale.DiscountAmount;
        sale.OrderId = null;
        sale.SaleDetails = details;

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var stockError = await DeductStockAsync(details, sale.WarehouseId);
            if (stockError is not null)
            {
                await tx.RollbackAsync();
                return (false, stockError, null);
            }

            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();

            foreach (var detail in details)
            {
                detail.SaleId = sale.SaleId;
                _db.InventoryMovements.Add(new InventoryMovement
                {
                    ShopId = CurrentShopId,
                    ProductId = detail.ProductId,
                    WarehouseId = sale.WarehouseId,
                    MovementType = "SALE",
                    QuantityDelta = -detail.Quantity,
                    ReferenceType = "Sale",
                    ReferenceId = sale.SaleId,
                    Notes = $"Sale #{sale.SaleId} completed.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null, sale);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<(bool Success, string? Error, Sale? Sale)> ConvertOrderToSaleAsync(int orderId, int warehouseId)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var order = await _db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.ShopId == CurrentShopId);

            if (order is null)
                return (false, "Order not found.", null);

            if (order.Status == "Cancelled")
                return (false, "Cancelled orders cannot be converted to a sale.", null);

            if (order.Status == "Completed")
                return (false, "Order is already completed.", null);

            if (order.OrderDetails.Count == 0)
                return (false, "Order has no line items.", null);

            if (await _db.Sales.AnyAsync(s => s.ShopId == CurrentShopId && s.OrderId == orderId && s.Status != "Cancelled"))
                return (false, "A sale already exists for this order.", null);

            if (!await _db.Warehouses.AnyAsync(w => w.WarehouseId == warehouseId && w.ShopId == CurrentShopId && w.IsActive))
                return (false, "Warehouse not found.", null);

            var details = order.OrderDetails.Select(d => new SaleDetail
            {
                ProductId = d.ProductId,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                LineTotal = d.Quantity * d.UnitPrice
            }).ToList();

            var sale = new Sale
            {
                ShopId = CurrentShopId,
                CustomerId = order.CustomerId,
                OrderId = order.OrderId,
                WarehouseId = warehouseId,
                SaleDate = DateTime.UtcNow,
                DiscountAmount = 0m,
                TotalAmount = details.Sum(d => d.LineTotal),
                Status = "Completed",
                SaleDetails = details
            };

            var stockError = await DeductStockAsync(details, warehouseId);
            if (stockError is not null)
            {
                await tx.RollbackAsync();
                return (false, stockError, null);
            }

            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();

            foreach (var detail in details)
            {
                detail.SaleId = sale.SaleId;
                _db.InventoryMovements.Add(new InventoryMovement
                {
                    ShopId = CurrentShopId,
                    ProductId = detail.ProductId,
                    WarehouseId = warehouseId,
                    MovementType = "SALE",
                    QuantityDelta = -detail.Quantity,
                    ReferenceType = "Sale",
                    ReferenceId = sale.SaleId,
                    Notes = $"Sale #{sale.SaleId} from Order #{order.OrderId}.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            order.Status = "Completed";
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null, sale);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private async Task<string?> DeductStockAsync(List<SaleDetail> details, int warehouseId)
    {
        var requiredByProduct = details
            .GroupBy(d => d.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        foreach (var req in requiredByProduct)
        {
            var inventory = await _db.Inventories.FirstOrDefaultAsync(i =>
                i.ShopId == CurrentShopId && i.ProductId == req.ProductId && i.WarehouseId == warehouseId);

            if (inventory is null || inventory.QuantityOnHand < req.Quantity)
                return $"Insufficient stock for product #{req.ProductId} in the selected warehouse.";
        }

        foreach (var req in requiredByProduct)
        {
            var inventory = await _db.Inventories.FirstOrDefaultAsync(i =>
                i.ShopId == CurrentShopId && i.ProductId == req.ProductId && i.WarehouseId == warehouseId);

            if (inventory is not null)
            {
                inventory.QuantityOnHand -= req.Quantity;
                inventory.UpdatedAt = DateTime.UtcNow;
            }
        }

        return null;
    }
}
