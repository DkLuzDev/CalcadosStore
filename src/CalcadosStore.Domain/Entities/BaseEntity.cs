namespace CalcadosStore.Domain.Entities;

/// <summary>
/// Base class for every entity that has a surrogate integer key and audit timestamps.
/// Keeping this in one place means adding a new "SoftDelete" or "RowVersion" column later
/// only requires touching this file instead of every entity.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}
