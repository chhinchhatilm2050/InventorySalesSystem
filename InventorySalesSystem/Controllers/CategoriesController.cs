using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers;

[Authorize(Roles = "ShopOwner,Staff")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        var categories = await _service.GetAllAsync();
        return View(categories);
    }

    public IActionResult Create() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
    {
        if (ModelState.IsValid && !string.IsNullOrWhiteSpace(category.Name) && await _service.NameExistsAsync(category.Name))
        {
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            if (Request.Form.ContainsKey("fromModal"))
            {
                ViewBag.CreateModel = category;
                ViewBag.ShowCreateModal = true;
                return View("Index", await _service.GetAllAsync());
            }
            return View(category);
        }

        await _service.CreateAsync(category);
        TempData["Success"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name,Description")] Category category)
    {
        if (id != category.CategoryId) return NotFound();

        var entity = await _service.GetByIdAsync(id);
        if (entity is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(category.Name) && await _service.NameExistsAsync(category.Name, id))
        {
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        entity.Name = category.Name;
        entity.Description = category.Description;
        await _service.UpdateAsync(entity);

        TempData["Success"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var updated = await _service.ToggleActiveAsync(id);
        TempData[updated ? "Success" : "Error"] = updated
            ? "Category status updated."
            : "Category not found.";
        return RedirectToAction(nameof(Index));
    }
}
