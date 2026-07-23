namespace CalcadosStore.Domain.Entities;

/// <summary>
/// A cart is persisted so it survives across sessions/devices once the customer logs in,
/// and so anonymous carts (identified by a cookie/session Guid) can be merged on login.
/// </summary>
public class Cart : BaseEntity
{
    public string? CustomerId { get; set; }     // null while anonymous
    public string AnonymousId { get; set; } = string.Empty; // cookie-based identifier

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public decimal Total => Items?.Sum(i => i.UnitPrice * i.Quantity) ?? 0m;
}
