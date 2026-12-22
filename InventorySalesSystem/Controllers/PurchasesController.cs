using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ShopOwner,Staff")]
public class PurchasesController : Controller
{
    private readonly IPurchaseService _service;

    public PurchasesController(IPurchaseService service) => _service = service;

    public async Task<IActionResult> Index(string? status)
    {
        var purchases = await _service.GetAllAsync(status);
        var vm = new PurchaseIndexViewModel
        {
            Purchases = purchases,
            Status = status
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var purchase = await _service.GetByIdAsync(id);
        if (purchase is null) return NotFound();
        return View(purchase);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new PurchaseCreateViewModel();
        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseCreateViewModel vm)
    {
        var cleanedItems = (vm.Items ?? new List<PurchaseLineItemViewModel>())
            .Where(i => i.ProductId.HasValue && i.Quantity > 0)
            .ToList();

        if (cleanedItems.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Add at least one valid product line (product and quantity).");
        }

        // detect duplicate products
        var duplicateProduct = cleanedItems
            .Where(i => i.ProductId.HasValue)
            .GroupBy(i => i.ProductId!.Value)
            .FirstOrDefault(g => g.Count() > 1);
        if (duplicateProduct != null)
        {
            ModelState.AddModelError(string.Empty, "Each product can appear only once in the purchase. Combine quantities into a single line.");
        }

        if (!ModelState.IsValid)
        {
            vm.Items = cleanedItems.Count > 0 ? cleanedItems : new List<PurchaseLineItemViewModel> { new() };
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        var purchase = new Purchase
        {
            SupplierId = vm.SupplierId!.Value,
            WarehouseId = vm.WarehouseId!.Value,
            PurchaseDate = vm.PurchaseDate,
            Status = "Pending"
        };

        var details = cleanedItems.Select(i => new PurchaseDetail
        {
            ProductId = i.ProductId!.Value,
            Quantity = i.Quantity,
            UnitCost = i.UnitCost,
            LineTotal = i.Quantity * i.UnitCost
        }).ToList();

        var result = await _service.CreateAsync(purchase, details);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not create purchase.");
            vm.Items = cleanedItems;
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        TempData["Success"] = $"Purchase #{result.Purchase!.PurchaseId} created.";
        return RedirectToAction(nameof(Details), new { id = result.Purchase.PurchaseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var result = await _service.CompleteAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Could not complete purchase.";
        }
        else
        {
            TempData["Success"] = "Purchase completed and stock updated.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateDropdownsAsync(PurchaseCreateViewModel vm)
    {
        var suppliers = await _service.GetSuppliersAsync();
        var warehouses = await _service.GetWarehousesAsync();
        var products = await _service.GetProductsAsync();

        vm.Suppliers = suppliers.Select(s => new SelectListItem { Value = s.SupplierId.ToString(), Text = s.Name });
        vm.Warehouses = warehouses.Select(w => new SelectListItem { Value = w.WarehouseId.ToString(), Text = $"{w.Code} - {w.Name}" });
        vm.Products = products.Select(p => new SelectListItem { Value = p.ProductId.ToString(), Text = $"{p.Sku} - {p.Name}" });
    }
}

