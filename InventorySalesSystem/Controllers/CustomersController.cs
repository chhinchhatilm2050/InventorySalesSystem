using InventorySalesSystem.Models.Entities;
using InventorySalesSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventorySalesSystem.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ShopOwner,Staff")]
public class CustomersController : Controller
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        var customers = await _service.GetAllAsync();
        return View(customers);
    }

    public IActionResult Create() => View(new Customer());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Phone,Email,Address")] Customer customer)
    {
        if (!ModelState.IsValid)
        {
            if (Request.Form.ContainsKey("fromModal"))
            {
                ViewBag.CreateModel = customer;
                ViewBag.ShowCreateModal = true;
                return View("Index", await _service.GetAllAsync());
            }
            return View(customer);
        }

        await _service.CreateAsync(customer);
        TempData["Success"] = "Customer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer is null) return NotFound();
        return View(customer);
    }

    public async Task<IActionResult> Details(int id)
    {
        var customer = await _service.GetDetailsAsync(id);
        if (customer is null) return NotFound();
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CustomerId,FullName,Phone,Email,Address")] Customer customer)
    {
        if (id != customer.CustomerId) return NotFound();

        var entity = await _service.GetByIdAsync(id);
        if (entity is null) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        entity.FullName = customer.FullName;
        entity.Phone = customer.Phone;
        entity.Email = customer.Email;
        entity.Address = customer.Address;
        await _service.UpdateAsync(entity);

        TempData["Success"] = "Customer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var updated = await _service.ToggleActiveAsync(id);
        TempData[updated ? "Success" : "Error"] = updated
            ? "Customer status updated."
            : "Customer not found.";
        return RedirectToAction(nameof(Index));
    }
}

