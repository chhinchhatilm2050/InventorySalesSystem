using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<bool> ToggleActiveAsync(int id);
}

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;

    public CustomerService(AppDbContext db) => _db = db;

    public Task<List<Customer>> GetAllAsync() =>
        _db.Customers.OrderBy(c => c.FullName).ToListAsync();

    public Task<Customer?> GetByIdAsync(int id) =>
        _db.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);

    public async Task CreateAsync(Customer customer)
    {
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
        var entity = await _db.Customers.FindAsync(id);
        if (entity is null) return false;

        entity.IsActive = !entity.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }
}
