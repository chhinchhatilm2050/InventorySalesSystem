using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class SaleCreateViewModel
{
    [Display(Name = "Customer (optional for walk-in)")]
    public int? CustomerId { get; set; }

    [Required(ErrorMessage = "Please select a warehouse.")]
    [Display(Name = "Warehouse")]
    public int? WarehouseId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Sale Date")]
    public DateTime SaleDate { get; set; } = DateTime.Today;

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Discount cannot be negative.")]
    [Display(Name = "Discount")]
    public decimal DiscountAmount { get; set; }

    public List<SaleLineItemViewModel> Items { get; set; } = new() { new SaleLineItemViewModel() };

    public IEnumerable<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
}

public class SaleLineItemViewModel
{
    [Required(ErrorMessage = "Select a product.")]
    [Display(Name = "Product")]
    public int? ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; } = 1;

    [Required]
    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Unit price must be zero or greater.")]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }
}
