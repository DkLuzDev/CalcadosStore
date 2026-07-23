namespace CalcadosStore.Domain.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = null!;

    // Snapshot fields: the order must keep showing the product exactly as it was
    // purchased even if the product is later edited, renamed or deleted.
    public string ProductNameSnapshot { get; set; } = string.Empty;
    public string SizeSnapshot { get; set; } = string.Empty;
    public string ColorSnapshot { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}
