using InventorySalesSystem.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class InventoryMovementIndexViewModel
{
    public IReadOnlyList<InventoryMovement> Movements { get; set; } = new List<InventoryMovement>();
    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> MovementTypes { get; set; } = new List<SelectListItem>();
    public int? ProductId { get; set; }
    public int? WarehouseId { get; set; }
    public string? MovementType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
