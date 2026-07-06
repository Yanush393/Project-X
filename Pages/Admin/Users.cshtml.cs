using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Admin;

[Authorize(Roles = "Admin")]
public class UsersModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public UsersModel(AppDbContext db, UserManager<User> userManager, RoleManager<ApplicationRole> roleManager)
    {
        _db = db;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public List<UserInfo> Users { get; set; } = new();

    public class UserInfo
    {
        public User User { get; set; } = default!;
        public string Role { get; set; } = "";
    }

    public async Task OnGetAsync()
    {
        var allUsers = await _db.Users.ToListAsync();
        foreach (var u in allUsers)
        {
            var roles = await _userManager.GetRolesAsync(u);
            Users.Add(new UserInfo { User = u, Role = roles.FirstOrDefault() ?? "Client" });
        }
    }

    public async Task<IActionResult> OnPostChangeRoleAsync(string userId, string newRole)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, newRole);
        }
        return RedirectToPage();
    }
}
