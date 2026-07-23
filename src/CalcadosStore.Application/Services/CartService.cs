using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _uow;
    public CartService(IUnitOfWork uow) => _uow = uow;

    public async Task<CartDto> GetCartAsync(string? customerId, string anonymousId)
    {
        var cart = await FindOrCreateCartAsync(customerId, anonymousId);
        return ToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(string? customerId, string anonymousId, int productVariantId, int quantity)
    {
        var cart = await FindOrCreateCartAsync(customerId, anonymousId);

        var variant = await _uow.ProductVariants.Query()
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == productVariantId)
            ?? throw new InvalidOperationException("Variação de produto não encontrada.");

        if (variant.StockQuantity < quantity)
            throw new InvalidOperationException("Estoque insuficiente para a quantidade solicitada.");

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductVariantId == productVariantId);
        if (existingItem is not null)
        {
            existingItem.Quantity += quantity;
            _uow.CartItems.Update(existingItem);
        }
        else
        {
            var item = new CartItem
            {
                CartId = cart.Id,
                ProductVariantId = productVariantId,
                Quantity = quantity,
                UnitPrice = variant.EffectivePrice
            };
            await _uow.CartItems.AddAsync(item);
        }

        await _uow.SaveChangesAsync();
        return await GetCartAsync(customerId, anonymousId);
    }

    public async Task<CartDto> UpdateQuantityAsync(string? customerId, string anonymousId, int cartItemId, int quantity)
    {
        var item = await _uow.CartItems.GetByIdAsync(cartItemId);
        if (item is not null)
        {
            if (quantity <= 0)
                _uow.CartItems.Remove(item);
            else
                item.Quantity = quantity;

            await _uow.SaveChangesAsync();
        }
        return await GetCartAsync(customerId, anonymousId);
    }

    public async Task<CartDto> RemoveItemAsync(string? customerId, string anonymousId, int cartItemId)
    {
        var item = await _uow.CartItems.GetByIdAsync(cartItemId);
        if (item is not null)
        {
            _uow.CartItems.Remove(item);
            await _uow.SaveChangesAsync();
        }
        return await GetCartAsync(customerId, anonymousId);
    }

    public async Task MergeAnonymousCartIntoCustomerAsync(string anonymousId, string customerId)
    {
        var anonymousCart = await _uow.Carts.Query()
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.AnonymousId == anonymousId && c.CustomerId == null);

        if (anonymousCart is null || !anonymousCart.Items.Any()) return;

        var customerCart = await FindOrCreateCartAsync(customerId, anonymousId);

        foreach (var item in anonymousCart.Items)
        {
            var existing = customerCart.Items.FirstOrDefault(i => i.ProductVariantId == item.ProductVariantId);
            if (existing is not null)
                existing.Quantity += item.Quantity;
            else
                await _uow.CartItems.AddAsync(new CartItem
                {
                    CartId = customerCart.Id,
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
        }

        anonymousCart.IsActive = false;
        _uow.Carts.Update(anonymousCart);
        await _uow.SaveChangesAsync();
    }

    private async Task<Cart> FindOrCreateCartAsync(string? customerId, string anonymousId)
    {
        Cart? cart = null;

        if (!string.IsNullOrEmpty(customerId))
        {
            cart = await _uow.Carts.Query()
                .Include(c => c.Items).ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Product).ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.IsActive);
        }

        if (cart is null && !string.IsNullOrEmpty(anonymousId))
        {
            cart = await _uow.Carts.Query()
                .Include(c => c.Items).ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Product).ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(c => c.AnonymousId == anonymousId && c.CustomerId == null && c.IsActive);
        }

        if (cart is null)
        {
            cart = new Cart { CustomerId = customerId, AnonymousId = anonymousId };
            await _uow.Carts.AddAsync(cart);
            await _uow.SaveChangesAsync();
        }

        return cart;
    }

    private static CartDto ToDto(Cart cart) => new()
    {
        CartId = cart.Id,
        Items = cart.Items.Select(i => new CartItemDto
        {
            CartItemId = i.Id,
            ProductVariantId = i.ProductVariantId,
            ProductName = i.ProductVariant.Product.Name,
            Size = i.ProductVariant.Size,
            Color = i.ProductVariant.Color,
            ImageUrl = i.ProductVariant.Product.Images?.FirstOrDefault(img => img.IsMain)?.Url,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList()
    };
}
