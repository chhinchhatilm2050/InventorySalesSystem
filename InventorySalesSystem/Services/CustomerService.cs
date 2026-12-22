using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer?> GetDetailsAsync(int id);
    Task CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<bool> ToggleActiveAsync(int id);
}

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public CustomerService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Customer>> GetAllAsync() =>
        _db.Customers.Where(c => c.ShopId == CurrentShopId).OrderBy(c => c.FullName).ToListAsync();

    public Task<Customer?> GetByIdAsync(int id) =>
        _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id && c.ShopId == CurrentShopId);

    public Task<Customer?> GetDetailsAsync(int id) =>
        _db.Customers
            .Include(c => c.Orders)
            .Include(c => c.Sales)
            .FirstOrDefaultAsync(c => c.CustomerId == id && c.ShopId == CurrentShopId);

    public async Task CreateAsync(Customer customer)
    {
        customer.ShopId = CurrentShopId;
        customer.IsActive = true;
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer customer)
    {
        _db.Customers.Update(customer);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var entity = await _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id && c.ShopId == CurrentShopId);
        if (entity is null) return false;

        entity.IsActive = !entity.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }
}
