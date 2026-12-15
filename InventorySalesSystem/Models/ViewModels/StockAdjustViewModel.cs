using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class StockAdjustViewModel
{
    [Required(ErrorMessage = "Please select a product.")]
    [Display(Name = "Product")]
    public int? ProductId { get; set; }

    [Required(ErrorMessage = "Please select a warehouse.")]
    [Display(Name = "Warehouse")]
    public int? WarehouseId { get; set; }

    [Required]
    [Range(-1000000, 1000000, ErrorMessage = "Quantity change must be between -1,000,000 and 1,000,000 and not zero.")]
    [Display(Name = "Quantity Change (+/-)")]
    public int? QuantityDelta { get; set; }

    [StringLength(255)]
    public string? Notes { get; set; }

    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
}
