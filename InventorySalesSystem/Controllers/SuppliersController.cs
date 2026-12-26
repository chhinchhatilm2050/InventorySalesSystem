using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ShopOwner,Staff")]
public class SuppliersController : Controller
{
    private readonly ISupplierService _service;

    public SuppliersController(ISupplierService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        var suppliers = await _service.GetAllAsync();
        return View(suppliers);
    }

    public IActionResult Create() => View(new Supplier());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Phone,Email,Address")] Supplier supplier)
    {
        if (!ModelState.IsValid)
        {
            if (Request.Form.ContainsKey("fromModal"))
            {
                ViewBag.CreateModel = supplier;
                ViewBag.ShowCreateModal = true;
                return View("Index", await _service.GetAllAsync());
            }
            return View(supplier);
        }

        await _service.CreateAsync(supplier);
        TempData["Success"] = "Supplier created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await _service.GetByIdAsync(id);
        if (supplier is null) return NotFound();
        return View(supplier);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("SupplierId,Name,Phone,Email,Address")] Supplier supplier)
    {
        if (id != supplier.SupplierId) return NotFound();

        var entity = await _service.GetByIdAsync(id);
        if (entity is null) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(supplier);
        }

        entity.Name = supplier.Name;
        entity.Phone = supplier.Phone;
        entity.Email = supplier.Email;
        entity.Address = supplier.Address;
        await _service.UpdateAsync(entity);

        TempData["Success"] = "Supplier updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var updated = await _service.ToggleActiveAsync(id);
        TempData[updated ? "Success" : "Error"] = updated
            ? "Supplier status updated."
            : "Supplier not found.";
        return RedirectToAction(nameof(Index));
    }
}

