using InventorySalesSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventorySalesSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Shop> Shops => Set<Shop>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseDetail> PurchaseDetails => Set<PurchaseDetail>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureShops(modelBuilder);
        ConfigureUsers(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureSuppliers(modelBuilder);
        ConfigureWarehouses(modelBuilder);
        ConfigureCustomers(modelBuilder);
        ConfigureProducts(modelBuilder);
        ConfigureInventories(modelBuilder);
        ConfigureInventoryMovements(modelBuilder);
        ConfigurePurchases(modelBuilder);
        ConfigurePurchaseDetails(modelBuilder);
        ConfigureOrders(modelBuilder);
        ConfigureOrderDetails(modelBuilder);
        ConfigureSales(modelBuilder);
        ConfigureSaleDetails(modelBuilder);
    }

    private static void ConfigureShops(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Shop>();
        entity.ToTable("Shops");
        entity.HasKey(e => e.ShopId);

        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Phone).HasMaxLength(30);
        entity.Property(e => e.Address).HasMaxLength(255);
        entity.Property(e => e.IsActive).HasDefaultValue(true);
        entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<User>();
        entity.ToTable("Users");
        entity.HasKey(e => e.UserId);

        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
        entity.Property(e => e.Role).HasMaxLength(30).IsRequired();
        entity.Property(e => e.IsActive).HasDefaultValue(true);
        entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasIndex(e => e.Email).IsUnique();

        entity.HasOne(e => e.Shop)
            .WithMany(s => s.Users)
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCategories(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Category>();
        entity.ToTable("Categories");
        entity.HasKey(e => e.CategoryId);

        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(255);
        entity.Property(e => e.IsActive).HasDefaultValue(true);
        entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(e => e.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasIndex(e => new { e.ShopId, e.Name }).IsUnique();

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureSuppliers(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Supplier>();
        entity.ToTable("Suppliers");
        entity.HasKey(e => e.SupplierId);

        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Phone).HasMaxLength(30);
        entity.Property(e => e.Email).HasMaxLength(150);
        entity.Property(e => e.Address).HasMaxLength(255);
        entity.Property(e => e.IsActive).HasDefaultValue(true);

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureWarehouses(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Warehouse>();
        entity.ToTable("Warehouses");
        entity.HasKey(e => e.WarehouseId);

        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Location).HasMaxLength(255);
        entity.Property(e => e.IsActive).HasDefaultValue(true);

        entity.HasIndex(e => new { e.ShopId, e.Code }).IsUnique();

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCustomers(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Customer>();
        entity.ToTable("Customers");
        entity.HasKey(e => e.CustomerId);

        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Phone).HasMaxLength(30);
        entity.Property(e => e.Email).HasMaxLength(150);
        entity.Property(e => e.Address).HasMaxLength(255);
        entity.Property(e => e.IsActive).HasDefaultValue(true);

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureProducts(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Product>();
        entity.ToTable("Products", t =>
        {
            t.HasCheckConstraint("CK_Products_UnitPrice", "[UnitPrice] >= 0");
            t.HasCheckConstraint("CK_Products_ReorderLevel", "[ReorderLevel] >= 0");
        });
        entity.HasKey(e => e.ProductId);

        entity.Property(e => e.Sku).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.ReorderLevel).HasDefaultValue(0);
        entity.Property(e => e.ImageUrl).HasMaxLength(255);
        entity.Property(e => e.Description).HasMaxLength(255);
        entity.Property(e => e.IsActive).HasDefaultValue(true);
        entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasIndex(e => new { e.ShopId, e.Sku }).IsUnique();

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Supplier)
            .WithMany(s => s.Products)
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureInventories(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Inventory>();
        entity.ToTable("Inventories");
        entity.HasKey(e => e.InventoryId);

        entity.Property(e => e.QuantityOnHand).HasDefaultValue(0);
        entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(e => e.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasIndex(e => new { e.ProductId, e.WarehouseId }).IsUnique();

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Product)
            .WithMany(p => p.Inventories)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Warehouse)
            .WithMany(w => w.Inventories)
            .HasForeignKey(e => e.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureInventoryMovements(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<InventoryMovement>();
        entity.ToTable("InventoryMovements");
        entity.HasKey(e => e.InventoryMovementId);

        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReferenceType).HasMaxLength(30);
        entity.Property(e => e.Notes).HasMaxLength(255);
        entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Product)
            .WithMany(p => p.InventoryMovements)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Warehouse)
            .WithMany(w => w.InventoryMovements)
            .HasForeignKey(e => e.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePurchases(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Purchase>();
        entity.ToTable("Purchases", t =>
        {
            t.HasCheckConstraint("CK_Purchases_TotalAmount", "[TotalAmount] >= 0");
        });
        entity.HasKey(e => e.PurchaseId);

        entity.Property(e => e.PurchaseDate).HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2).HasDefaultValue(0m);

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Supplier)
            .WithMany(s => s.Purchases)
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Warehouse)
            .WithMany(w => w.Purchases)
            .HasForeignKey(e => e.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePurchaseDetails(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<PurchaseDetail>();
        entity.ToTable("PurchaseDetails", t =>
        {
            t.HasCheckConstraint("CK_PurchaseDetails_UnitCost", "[UnitCost] >= 0");
            t.HasCheckConstraint("CK_PurchaseDetails_LineTotal", "[LineTotal] >= 0");
        });
        entity.HasKey(e => e.PurchaseDetailId);

        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.LineTotal).HasPrecision(18, 2);

        entity.HasOne(e => e.Purchase)
            .WithMany(p => p.PurchaseDetails)
            .HasForeignKey(e => e.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Product)
            .WithMany(p => p.PurchaseDetails)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureOrders(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Order>();
        entity.ToTable("Orders", t =>
        {
            t.HasCheckConstraint("CK_Orders_TotalAmount", "[TotalAmount] >= 0");
        });
        entity.HasKey(e => e.OrderId);

        entity.Property(e => e.OrderDate).HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2).HasDefaultValue(0m);

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureOrderDetails(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<OrderDetail>();
        entity.ToTable("OrderDetails", t =>
        {
            t.HasCheckConstraint("CK_OrderDetails_UnitPrice", "[UnitPrice] >= 0");
            t.HasCheckConstraint("CK_OrderDetails_LineTotal", "[LineTotal] >= 0");
        });
        entity.HasKey(e => e.OrderDetailId);

        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.LineTotal).HasPrecision(18, 2);

        entity.HasOne(e => e.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(e => e.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Product)
            .WithMany(p => p.OrderDetails)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureSales(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Sale>();
        entity.ToTable("Sales", t =>
        {
            t.HasCheckConstraint("CK_Sales_DiscountAmount", "[DiscountAmount] >= 0");
            t.HasCheckConstraint("CK_Sales_TotalAmount", "[TotalAmount] >= 0");
        });
        entity.HasKey(e => e.SaleId);

        entity.Property(e => e.SaleDate).HasDefaultValueSql("SYSUTCDATETIME()");
        entity.Property(e => e.DiscountAmount).HasPrecision(18, 2).HasDefaultValue(0m);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2).HasDefaultValue(0m);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

        entity.HasOne(e => e.Shop)
            .WithMany()
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.Customer)
            .WithMany(c => c.Sales)
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasOne(e => e.Order)
            .WithMany(o => o.Sales)
            .HasForeignKey(e => e.OrderId)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasOne(e => e.Warehouse)
            .WithMany(w => w.Sales)
            .HasForeignKey(e => e.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureSaleDetails(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<SaleDetail>();
        entity.ToTable("SaleDetails", t =>
        {
            t.HasCheckConstraint("CK_SaleDetails_Quantity", "[Quantity] >= 0");
            t.HasCheckConstraint("CK_SaleDetails_UnitPrice", "[UnitPrice] >= 0");
            t.HasCheckConstraint("CK_SaleDetails_LineTotal", "[LineTotal] >= 0");
        });
        entity.HasKey(e => e.SaleDetailId);

        entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.LineTotal).HasPrecision(18, 2);

        entity.HasOne(e => e.Sale)
            .WithMany(s => s.SaleDetails)
            .HasForeignKey(e => e.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Product)
            .WithMany(p => p.SaleDetails)
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
