using CalcadosStore.Application.Common;
using CalcadosStore.Application.DTOs;
using CalcadosStore.Domain.Entities;

namespace CalcadosStore.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductListItemDto>> SearchAsync(ProductFilter filter);
    Task<ProductDetailDto?> GetDetailBySlugAsync(string slug);

    // Admin CRUD
    Task<Product?> GetForEditAsync(int id);
    Task<int> CreateAsync(ProductEditDto dto);
    Task UpdateAsync(ProductEditDto dto);
    Task DeleteAsync(int id);
    Task<IReadOnlyList<Product>> GetAllForAdminAsync();
}

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<int> CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}

public interface IBrandService
{
    Task<IReadOnlyList<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(int id);
    Task<int> CreateAsync(Brand brand);
    Task UpdateAsync(Brand brand);
    Task DeleteAsync(int id);
}

public interface ICartService
{
    Task<CartDto> GetCartAsync(string? customerId, string anonymousId);
    Task<CartDto> AddItemAsync(string? customerId, string anonymousId, int productVariantId, int quantity);
    Task<CartDto> UpdateQuantityAsync(string? customerId, string anonymousId, int cartItemId, int quantity);
    Task<CartDto> RemoveItemAsync(string? customerId, string anonymousId, int cartItemId);
    Task MergeAnonymousCartIntoCustomerAsync(string anonymousId, string customerId);
}

public interface IOrderService
{
    Task<OrderConfirmationDto> PlaceOrderAsync(string customerId, string anonymousId, CheckoutRequest request);
    Task<Order?> GetByIdAsync(int orderId, string? customerId = null);
    Task<IReadOnlyList<Order>> GetByCustomerAsync(string customerId);
    Task<IReadOnlyList<Order>> GetAllForAdminAsync();
    Task UpdateStatusAsync(int orderId, Domain.Enums.OrderStatus status);
}

public interface IContactService
{
    Task SubmitAsync(ContactMessage message);
    Task<IReadOnlyList<ContactMessage>> GetAllAsync();
}
