using Microsoft.AspNetCore.Identity;

namespace AutoMors.Models;

public class ApplicationRole : IdentityRole
{
    public string Description { get; set; } = string.Empty;
}
