using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Profile;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public User CurrentUser { get; set; } = default!;
    public int OrderCount { get; set; }
    public int TestDriveCount { get; set; }
    public int ContractCount { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return RedirectToPage("/Account/Login");

        var user = await _db.Users.FindAsync(userId);
        if (user == null) return RedirectToPage("/Account/Login");

        CurrentUser = user;
        OrderCount = await _db.Orders.CountAsync(o => o.UserId == userId);
        TestDriveCount = await _db.TestDrives.CountAsync(t => t.UserId == userId);
        ContractCount = await _db.Contracts
            .Include(c => c.Order)
            .CountAsync(c => c.Order!.UserId == userId);
        return Page();
    }
}
