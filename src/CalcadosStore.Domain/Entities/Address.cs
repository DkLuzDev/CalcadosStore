namespace CalcadosStore.Domain.Entities;

public class Address : BaseEntity
{
    public string CustomerId { get; set; } = string.Empty; // FK to ApplicationUser.Id (Identity string key)

    public string Label { get; set; } = "Principal";
    public string ZipCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string? Complement { get; set; }
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
