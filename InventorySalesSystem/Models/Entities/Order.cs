namespace InventorySalesSystem.Models.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int ShopId { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    public Shop? Shop { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
