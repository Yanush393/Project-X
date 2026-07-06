using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Manager;

[Authorize(Roles = "Manager,Admin")]
public class DashboardModel : PageModel
{
    private readonly AppDbContext _db;
    public DashboardModel(AppDbContext db) => _db = db;

    public int MyOrdersCount { get; set; }
    public int NewOrdersCount { get; set; }
    public int PendingTestDrives { get; set; }
    public int PendingContracts { get; set; }
    public List<Order> RecentOrders { get; set; } = new();
    public List<TestDrive> RecentTestDrives { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        MyOrdersCount = await _db.Orders.CountAsync(o => o.ManagerId == userId);
        NewOrdersCount = await _db.Orders.CountAsync(o => o.Status == "Новая");
        PendingTestDrives = await _db.TestDrives.CountAsync(t => t.Status == "Ожидает подтверждения");
        PendingContracts = await _db.Contracts.CountAsync(c => c.IsSignedByClient && !c.IsConfirmedByManager);

        RecentOrders = await _db.Orders
            .Include(o => o.User).Include(o => o.Car)
            .OrderByDescending(o => o.OrderDate).Take(5).ToListAsync();

        RecentTestDrives = await _db.TestDrives
            .Include(t => t.User).Include(t => t.Car)
            .Where(t => t.Status == "Ожидает подтверждения")
            .OrderBy(t => t.PreferredDate).Take(5).ToListAsync();
    }
}
