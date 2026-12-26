using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class ConvertOrderToSaleViewModel
{
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Please select a warehouse.")]
    [Display(Name = "Fulfilling Warehouse")]
    public int? WarehouseId { get; set; }

    public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
}
