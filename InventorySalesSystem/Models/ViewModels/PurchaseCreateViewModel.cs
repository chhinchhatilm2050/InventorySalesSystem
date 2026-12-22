using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class PurchaseCreateViewModel
{
    [Required(ErrorMessage = "Please select a supplier.")]
    [Display(Name = "Supplier")]
    public int? SupplierId { get; set; }

    [Required(ErrorMessage = "Please select a warehouse.")]
    [Display(Name = "Warehouse")]
    public int? WarehouseId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Purchase Date")]
    public DateTime PurchaseDate { get; set; } = DateTime.Today;

    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public List<PurchaseLineItemViewModel> Items { get; set; } = new() { new PurchaseLineItemViewModel() };

    public IEnumerable<SelectListItem> Suppliers { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
}

public class PurchaseLineItemViewModel
{
    [Required(ErrorMessage = "Select a product.")]
    [Display(Name = "Product")]
    public int? ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; } = 1;

    [Required]
    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Unit cost must be zero or greater.")]
    [Display(Name = "Unit Cost")]
    public decimal UnitCost { get; set; }
}
