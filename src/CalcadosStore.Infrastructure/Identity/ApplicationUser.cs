using Microsoft.AspNetCore.Identity;

namespace CalcadosStore.Infrastructure.Identity;

/// <summary>
/// Extending IdentityUser instead of writing custom auth from scratch gives us
/// battle-tested password hashing, lockout, email confirmation and role management
/// for free, while still letting us add store-specific fields like FullName/Phone.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
