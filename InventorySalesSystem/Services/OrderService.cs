using InventorySalesSystem.Data;
using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync(string? status = null);
    Task<Order?> GetByIdAsync(int id);
    Task<List<Customer>> GetCustomersAsync();
    Task<List<Product>> GetProductsAsync();
    Task<(bool Success, string? Error, Order? Order)> CreateAsync(Order order, List<OrderDetail> details);
    Task<(bool Success, string? Error)> CancelAsync(int orderId);
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ICurrentShopService _currentShop;

    public OrderService(AppDbContext db, ICurrentShopService currentShop)
    {
        _db = db;
        _currentShop = currentShop;
    }

    private int CurrentShopId => _currentShop.ShopId ?? throw new InvalidOperationException("No active shop in current session.");

    public Task<List<Order>> GetAllAsync(string? status = null)
    {
        var query = _db.Orders
            .Include(o => o.Customer)
            .Where(o => o.ShopId == CurrentShopId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalized = status.Trim();
            query = query.Where(o => o.Status == normalized);
        }

        return query
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderId)
            .ToListAsync();
    }

    public Task<Order?> GetByIdAsync(int id) =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(o => o.OrderId == id && o.ShopId == CurrentShopId);

    public Task<List<Customer>> GetCustomersAsync() =>
        _db.Customers.Where(c => c.ShopId == CurrentShopId && c.IsActive).OrderBy(c => c.FullName).ToListAsync();

    public Task<List<Product>> GetProductsAsync() =>
        _db.Products.Where(p => p.ShopId == CurrentShopId && p.IsActive).OrderBy(p => p.Name).ToListAsync();

    public async Task<(bool Success, string? Error, Order? Order)> CreateAsync(Order order, List<OrderDetail> details)
    {
        if (details.Count == 0)
            return (false, "Add at least one product line.", null);

        if (!await _db.Customers.AnyAsync(c => c.CustomerId == order.CustomerId && c.ShopId == CurrentShopId && c.IsActive))
            return (false, "Customer not found.", null);

        var productIds = details.Select(d => d.ProductId).Distinct().ToList();
        var existingCount = await _db.Products.CountAsync(p => p.ShopId == CurrentShopId && p.IsActive && productIds.Contains(p.ProductId));
        if (existingCount != productIds.Count)
            return (false, "One or more selected products are invalid.", null);

        foreach (var d in details)
        {
            if (d.Quantity <= 0) return (false, "Each line quantity must be at least 1.", null);
            if (d.UnitPrice < 0) return (false, "Unit price cannot be negative.", null);
            d.LineTotal = d.Quantity * d.UnitPrice;
        }

        order.ShopId = CurrentShopId;
        order.Status = "Pending";
        order.TotalAmount = details.Sum(d => d.LineTotal);
        order.OrderDetails = details;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return (true, null, order);
    }

    public async Task<(bool Success, string? Error)> CancelAsync(int orderId)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId && o.ShopId == CurrentShopId);
        if (order is null)
            return (false, "Order not found.");

        if (order.Status == "Cancelled")
            return (false, "Order is already cancelled.");

        if (order.Status == "Completed")
            return (false, "Completed orders cannot be cancelled.");

        order.Status = "Cancelled";
        await _db.SaveChangesAsync();
        return (true, null);
    }
}
