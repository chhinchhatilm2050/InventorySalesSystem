using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IDashboardService
{
    Task<ShopDashboardViewModel> GetShopDashboardAsync();
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public DashboardService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public async Task<ShopDashboardViewModel> GetShopDashboardAsync()
    {
        var todayUtc = DateTime.UtcNow.Date;

        var totalProducts = await _db.Products.CountAsync(p => p.ShopId == CurrentShopId && p.IsActive);

        var lowStockQuery = _db.Inventories
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .Where(i => i.ShopId == CurrentShopId && i.Product != null && i.Product.IsActive && i.QuantityOnHand <= i.Product.ReorderLevel);

        var lowStockItems = await lowStockQuery
            .OrderBy(i => i.QuantityOnHand)
            .ToListAsync();

        var todaySales = await _db.Sales
            .Where(s => s.ShopId == CurrentShopId && s.Status == "Completed" && s.SaleDate >= todayUtc)
            .ToListAsync();

        var pendingOrders = await _db.Orders
            .Where(o => o.ShopId == CurrentShopId && o.Status == "Pending")
            .ToListAsync();

        var recentMovements = await _db.InventoryMovements
            .Include(m => m.Product)
            .Include(m => m.Warehouse)
            .Where(m => m.ShopId == CurrentShopId)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.InventoryMovementId)
            .Take(10)
            .ToListAsync();

        return new ShopDashboardViewModel
        {
            TotalProducts = totalProducts,
            LowStockCount = lowStockItems.Count,
            TodaySalesCount = todaySales.Count,
            TodaySalesTotal = todaySales.Sum(s => s.TotalAmount),
            PendingOrdersCount = pendingOrders.Count,
            PendingOrdersTotal = pendingOrders.Sum(o => o.TotalAmount),
            LowStockItems = lowStockItems.Take(10).ToList(),
            RecentMovements = recentMovements
        };
    }
}
