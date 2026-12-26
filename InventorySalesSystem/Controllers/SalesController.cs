using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Controllers;

[Authorize(Roles = "ShopOwner,Staff")]
public class SalesController : Controller
{
    private readonly ISaleService _service;

    public SalesController(ISaleService service) => _service = service;

    public async Task<IActionResult> Index(string? status)
    {
        var sales = await _service.GetAllAsync(status);
        var vm = new SaleIndexViewModel
        {
            Sales = sales,
            Status = status
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var sale = await _service.GetByIdAsync(id);
        if (sale is null) return NotFound();
        return View(sale);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new SaleCreateViewModel();
        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleCreateViewModel vm)
    {
        var cleanedItems = (vm.Items ?? new List<SaleLineItemViewModel>())
            .Where(i => i.ProductId.HasValue && i.Quantity > 0)
            .ToList();

        if (cleanedItems.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Add at least one valid product line (product and quantity).");
        }

        var duplicateProduct = cleanedItems
            .Where(i => i.ProductId.HasValue)
            .GroupBy(i => i.ProductId!.Value)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicateProduct != null)
        {
            ModelState.AddModelError(string.Empty, "Each product can appear only once in the sale. Combine quantities into a single line.");
        }

        if (!ModelState.IsValid)
        {
            vm.Items = cleanedItems.Count > 0 ? cleanedItems : new List<SaleLineItemViewModel> { new() };
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        var sale = new Sale
        {
            CustomerId = vm.CustomerId,
            WarehouseId = vm.WarehouseId!.Value,
            SaleDate = vm.SaleDate,
            DiscountAmount = vm.DiscountAmount,
            Status = "Completed"
        };

        var details = cleanedItems.Select(i => new SaleDetail
        {
            ProductId = i.ProductId!.Value,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.Quantity * i.UnitPrice
        }).ToList();

        var result = await _service.CreateAsync(sale, details);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not complete sale.");
            vm.Items = cleanedItems;
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        TempData["Success"] = $"Sale #{result.Sale!.SaleId} completed.";
        return RedirectToAction(nameof(Details), new { id = result.Sale.SaleId });
    }

    private async Task PopulateDropdownsAsync(SaleCreateViewModel vm)
    {
        var customers = await _service.GetCustomersAsync();
        var warehouses = await _service.GetWarehousesAsync();
        var products = await _service.GetProductsAsync();

        vm.Customers = customers.Select(c => new SelectListItem { Value = c.CustomerId.ToString(), Text = c.FullName });
        vm.Warehouses = warehouses.Select(w => new SelectListItem { Value = w.WarehouseId.ToString(), Text = $"{w.Code} - {w.Name}" });
        vm.Products = products.Select(p => new SelectListItem { Value = p.ProductId.ToString(), Text = $"{p.Sku} - {p.Name}" });
    }
}
