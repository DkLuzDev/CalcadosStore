namespace CalcadosStore.Domain.Entities;

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    public int ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = null!;

    public int Quantity { get; set; }

    /// <summary>Price captured at the moment the item was added, so later price changes
    /// don't silently alter an unfinished cart.</summary>
    public decimal UnitPrice { get; set; }
}
