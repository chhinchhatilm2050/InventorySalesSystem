using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Models.ViewModels;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventorySalesSystem.Controllers;

[Authorize(Roles = "ShopOwner,Staff")]
public class ProductsController : Controller
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    public async Task<IActionResult> Index(int? categoryId, string? search)
    {
        var products = await _service.GetAllAsync(categoryId, search);
        var categories = await _service.GetCategoriesAsync();

        var vm = new ProductIndexViewModel
        {
            Products = products,
            CategoryId = categoryId,
            Search = search,
            Categories = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name
            })
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new ProductViewModel();
        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductViewModel vm)
    {
        if (!string.IsNullOrWhiteSpace(vm.Sku) && await _service.SkuExistsAsync(vm.Sku))
        {
            ModelState.AddModelError(nameof(ProductViewModel.Sku), "A product with this SKU already exists.");
        }

        if (!await _service.CategoryBelongsToShopAsync(vm.CategoryId))
        {
            ModelState.AddModelError(nameof(ProductViewModel.CategoryId), "Invalid category.");
        }

        if (vm.SupplierId.HasValue && !await _service.SupplierBelongsToShopAsync(vm.SupplierId.Value))
        {
            ModelState.AddModelError(nameof(ProductViewModel.SupplierId), "Invalid supplier.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        var product = new Product
        {
            Sku = vm.Sku.Trim(),
            Name = vm.Name.Trim(),
            UnitPrice = vm.UnitPrice,
            ReorderLevel = vm.ReorderLevel,
            ImageUrl = NormalizeOptional(vm.ImageUrl),
            Description = NormalizeOptional(vm.Description),
            CategoryId = vm.CategoryId,
            SupplierId = vm.SupplierId
        };

        await _service.CreateAsync(product);
        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound();

        var vm = new ProductViewModel
        {
            ProductId = product.ProductId,
            Sku = product.Sku,
            Name = product.Name,
            UnitPrice = product.UnitPrice,
            ReorderLevel = product.ReorderLevel,
            ImageUrl = product.ImageUrl,
            Description = product.Description,
            CategoryId = product.CategoryId,
            SupplierId = product.SupplierId,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };

        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductViewModel vm)
    {
        if (id != vm.ProductId) return NotFound();

        var entity = await _service.GetByIdAsync(id);
        if (entity is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(vm.Sku) && await _service.SkuExistsAsync(vm.Sku, id))
        {
            ModelState.AddModelError(nameof(ProductViewModel.Sku), "A product with this SKU already exists.");
        }

        if (!await _service.CategoryBelongsToShopAsync(vm.CategoryId))
        {
            ModelState.AddModelError(nameof(ProductViewModel.CategoryId), "Invalid category.");
        }

        if (vm.SupplierId.HasValue && !await _service.SupplierBelongsToShopAsync(vm.SupplierId.Value))
        {
            ModelState.AddModelError(nameof(ProductViewModel.SupplierId), "Invalid supplier.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(vm);
            return View(vm);
        }

        entity.Sku = vm.Sku.Trim();
        entity.Name = vm.Name.Trim();
        entity.UnitPrice = vm.UnitPrice;
        entity.ReorderLevel = vm.ReorderLevel;
        entity.ImageUrl = NormalizeOptional(vm.ImageUrl);
        entity.Description = NormalizeOptional(vm.Description);
        entity.CategoryId = vm.CategoryId;
        entity.SupplierId = vm.SupplierId;
        entity.IsActive = vm.IsActive;

        await _service.UpdateAsync(entity);
        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var updated = await _service.ToggleActiveAsync(id);
        TempData[updated ? "Success" : "Error"] = updated
            ? "Product status updated."
            : "Product not found.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(ProductViewModel vm)
    {
        var categories = await _service.GetCategoriesAsync();
        var suppliers = await _service.GetSuppliersAsync();

        vm.Categories = categories.Select(c => new SelectListItem
        {
            Value = c.CategoryId.ToString(),
            Text = c.Name
        });

        vm.Suppliers = suppliers.Select(s => new SelectListItem
        {
            Value = s.SupplierId.ToString(),
            Text = s.Name
        });
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
