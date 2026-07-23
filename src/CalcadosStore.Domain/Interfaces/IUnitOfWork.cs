using CalcadosStore.Domain.Entities;

namespace CalcadosStore.Domain.Interfaces;

/// <summary>
/// Groups all repositories behind a single SaveChangesAsync so that, e.g., creating an
/// Order and its OrderItems commits as one atomic transaction.
/// </summary>
public interface IUnitOfWork
{
    IRepository<Category> Categories { get; }
    IRepository<Brand> Brands { get; }
    IRepository<Product> Products { get; }
    IRepository<ProductVariant> ProductVariants { get; }
    IRepository<ProductImage> ProductImages { get; }
    IRepository<Cart> Carts { get; }
    IRepository<CartItem> CartItems { get; }
    IRepository<Order> Orders { get; }
    IRepository<OrderItem> OrderItems { get; }
    IRepository<Address> Addresses { get; }
    IRepository<ContactMessage> ContactMessages { get; }

    Task<int> SaveChangesAsync();
}
