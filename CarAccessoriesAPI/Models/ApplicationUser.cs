using Microsoft.AspNetCore.Identity;

namespace CarAccessoriesAPI.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Staff"; // "Admin", "Manager", "Staff"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
