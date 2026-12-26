using InventorySalesSystem.Models.Entities;

namespace InventorySalesSystem.Models.ViewModels;

public class ShopDashboardViewModel
{
    public int TotalProducts { get; set; }
    public int LowStockCount { get; set; }
    public int TodaySalesCount { get; set; }
    public decimal TodaySalesTotal { get; set; }
    public int PendingOrdersCount { get; set; }
    public decimal PendingOrdersTotal { get; set; }
    public IReadOnlyList<InventoryMovement> RecentMovements { get; set; } = new List<InventoryMovement>();
    public IReadOnlyList<Inventory> LowStockItems { get; set; } = new List<Inventory>();
}
