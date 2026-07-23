using CalcadosStore.Domain.Entities;
using CalcadosStore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Keep money and lookup fields tight and indexed - cheap to do now, painful to
        // retrofit once the catalog has thousands of rows.
        builder.Entity<Product>(e =>
        {
            e.Property(p => p.Price).HasColumnType("decimal(10,2)");
            e.HasIndex(p => p.Slug).IsUnique();
            e.HasOne(p => p.Brand).WithMany(b => b.Products).HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProductVariant>(e =>
        {
            e.Property(v => v.PriceOverride).HasColumnType("decimal(10,2)");
            e.HasIndex(v => v.Sku).IsUnique();
        });

        builder.Entity<Category>(e =>
        {
            e.HasIndex(c => c.Slug).IsUnique();
            e.HasOne(c => c.ParentCategory).WithMany(c => c.SubCategories)
             .HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Brand>(e => e.HasIndex(b => b.Slug).IsUnique());

        builder.Entity<CartItem>(e => e.Property(i => i.UnitPrice).HasColumnType("decimal(10,2)"));

        builder.Entity<Order>(e =>
        {
            e.Property(o => o.Subtotal).HasColumnType("decimal(10,2)");
            e.Property(o => o.Total).HasColumnType("decimal(10,2)");
            e.Property(o => o.ShippingCost).HasColumnType("decimal(10,2)");
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.HasOne(o => o.ShippingAddress).WithMany(a => a.Orders)
             .HasForeignKey(o => o.ShippingAddressId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<OrderItem>(e => e.Property(i => i.UnitPrice).HasColumnType("decimal(10,2)"));
    }
}
