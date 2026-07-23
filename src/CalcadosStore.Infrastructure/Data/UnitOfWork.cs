using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Interfaces;

namespace CalcadosStore.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Categories = new Repository<Category>(context);
        Brands = new Repository<Brand>(context);
        Products = new Repository<Product>(context);
        ProductVariants = new Repository<ProductVariant>(context);
        ProductImages = new Repository<ProductImage>(context);
        Carts = new Repository<Cart>(context);
        CartItems = new Repository<CartItem>(context);
        Orders = new Repository<Order>(context);
        OrderItems = new Repository<OrderItem>(context);
        Addresses = new Repository<Address>(context);
        ContactMessages = new Repository<ContactMessage>(context);
    }

    public IRepository<Category> Categories { get; }
    public IRepository<Brand> Brands { get; }
    public IRepository<Product> Products { get; }
    public IRepository<ProductVariant> ProductVariants { get; }
    public IRepository<ProductImage> ProductImages { get; }
    public IRepository<Cart> Carts { get; }
    public IRepository<CartItem> CartItems { get; }
    public IRepository<Order> Orders { get; }
    public IRepository<OrderItem> OrderItems { get; }
    public IRepository<Address> Addresses { get; }
    public IRepository<ContactMessage> ContactMessages { get; }

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
