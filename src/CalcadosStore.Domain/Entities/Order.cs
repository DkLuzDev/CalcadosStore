using CalcadosStore.Domain.Enums;

namespace CalcadosStore.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public int ShippingAddressId { get; set; }
    public Address ShippingAddress { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.AguardandoPagamento;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pendente;

    public string PaymentMethod { get; set; } = string.Empty; // ex: "Pix", "CartaoCredito", "Boleto"
    public string? PaymentTransactionId { get; set; }

    public string ShippingMethod { get; set; } = string.Empty; // ex: "PAC", "SEDEX"
    public decimal ShippingCost { get; set; }
    public int EstimatedShippingDays { get; set; }

    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
