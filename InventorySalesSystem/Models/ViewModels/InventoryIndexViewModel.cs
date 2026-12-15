using InventorySalesSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class InventoryIndexViewModel
{
    public IReadOnlyList<Inventory> Items { get; set; } = new List<Inventory>();
    public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
    public int? WarehouseId { get; set; }
    public int? ProductId { get; set; }
    public bool LowStockOnly { get; set; }
}
