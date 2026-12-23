using System.ComponentModel.DataAnnotations;
using InventorySalesSystem.Models.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Models.ViewModels;

public class ProductViewModel
{
    public int ProductId { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "SKU")]
    [SafeText]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    [SafeText]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "Unit price must be zero or greater.")]
    [Display(Name = "Unit Price")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Reorder level must be zero or greater.")]
    [Display(Name = "Reorder Level")]
    public int ReorderLevel { get; set; }

    [StringLength(255)]
    [Display(Name = "Image URL")]
    [SafeText]
    public string? ImageUrl { get; set; }

    [StringLength(255)]
    [SafeText]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Supplier")]
    public int? SupplierId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Suppliers { get; set; } = new List<SelectListItem>();
}
