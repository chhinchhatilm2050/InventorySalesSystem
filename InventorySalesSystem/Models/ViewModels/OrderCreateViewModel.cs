using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class OrderCreateViewModel
{
    [Required(ErrorMessage = "Please select a customer.")]
    [Display(Name = "Customer")]
    public int? CustomerId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Order Date")]
    public DateTime OrderDate { get; set; } = DateTime.Today;

    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public List<OrderLineItemViewModel> Items { get; set; } = new() { new OrderLineItemViewModel() };

    public IEnumerable<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
}

public class OrderLineItemViewModel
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
