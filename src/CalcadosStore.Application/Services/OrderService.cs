using CalcadosStore.Application.DTOs;
using CalcadosStore.Application.Interfaces;
using CalcadosStore.Domain.Entities;
using CalcadosStore.Domain.Enums;
using CalcadosStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CalcadosStore.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly ICartService _cartService;
    private readonly IPaymentGateway _paymentGateway;

    public OrderService(IUnitOfWork uow, ICartService cartService, IPaymentGateway paymentGateway)
    {
        _uow = uow;
        _cartService = cartService;
        _paymentGateway = paymentGateway;
    }

    public async Task<OrderConfirmationDto> PlaceOrderAsync(string customerId, string anonymousId, CheckoutRequest request)
    {
        var cart = await _cartService.GetCartAsync(customerId, anonymousId);
        if (!cart.Items.Any())
            throw new InvalidOperationException("O carrinho está vazio.");

        // Persist/refresh the shipping address for this customer.
        var address = new Address
        {
            CustomerId = customerId,
            Label = request.Address.Label,
            ZipCode = request.Address.ZipCode,
            Street = request.Address.Street,
            Number = request.Address.Number,
            Complement = request.Address.Complement,
            District = request.Address.District,
            City = request.Address.City,
            State = request.Address.State
        };
        await _uow.Addresses.AddAsync(address);
        await _uow.SaveChangesAsync();

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            CustomerId = customerId,
            ShippingAddressId = address.Id,
            ShippingMethod = request.ShippingMethod,
            ShippingCost = request.ShippingCost,
            PaymentMethod = request.PaymentMethod,
            Subtotal = cart.Total,
            Total = cart.Total + request.ShippingCost,
            Status = OrderStatus.AguardandoPagamento,
            PaymentStatus = PaymentStatus.Pendente
        };

        foreach (var item in cart.Items)
        {
            var variant = await _uow.ProductVariants.Query()
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == item.ProductVariantId)
                ?? throw new InvalidOperationException("Variação de produto não encontrada durante o checkout.");

            if (variant.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Estoque insuficiente para {variant.Product.Name} ({variant.Size}/{variant.Color}).");

            variant.StockQuantity -= item.Quantity;
            _uow.ProductVariants.Update(variant);

            order.Items.Add(new OrderItem
            {
                ProductVariantId = item.ProductVariantId,
                ProductNameSnapshot = item.ProductName,
                SizeSnapshot = item.Size,
                ColorSnapshot = item.Color,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        await _uow.Orders.AddAsync(order);
        await _uow.SaveChangesAsync();

        var paymentResult = await _paymentGateway.ProcessPaymentAsync(new PaymentRequest
        {
            OrderNumber = order.OrderNumber,
            Amount = order.Total,
            PaymentMethod = request.PaymentMethod,
            CustomerEmail = string.Empty,
            CustomerName = string.Empty
        });

        if (paymentResult.Success)
        {
            order.PaymentStatus = PaymentStatus.Aprovado;
            order.Status = OrderStatus.PagamentoAprovado;
            order.PaymentTransactionId = paymentResult.TransactionId;
        }

        _uow.Orders.Update(order);
        await _uow.SaveChangesAsync();

        // Clear the cart items that were converted into the order.
        foreach (var item in cart.Items)
            await _cartService.RemoveItemAsync(customerId, anonymousId, item.CartItemId);

        return new OrderConfirmationDto
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Total = order.Total,
            PaymentRedirectUrl = paymentResult.RedirectUrl
        };
    }

    public async Task<Order?> GetByIdAsync(int orderId, string? customerId = null)
    {
        var query = _uow.Orders.Query()
            .Include(o => o.Items)
            .Include(o => o.ShippingAddress)
            .Where(o => o.Id == orderId);

        if (!string.IsNullOrEmpty(customerId))
            query = query.Where(o => o.CustomerId == customerId);

        return await query.FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<Order>> GetByCustomerAsync(string customerId)
    {
        return await _uow.Orders.Query()
            .Include(o => o.Items)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Order>> GetAllForAdminAsync()
    {
        return await _uow.Orders.Query()
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task UpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _uow.Orders.GetByIdAsync(orderId)
            ?? throw new InvalidOperationException("Pedido não encontrado.");

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        _uow.Orders.Update(order);
        await _uow.SaveChangesAsync();
    }

    private static string GenerateOrderNumber() =>
        $"PED{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";
}
