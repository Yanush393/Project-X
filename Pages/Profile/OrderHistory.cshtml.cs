using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Profile;

[Authorize]
public class OrderHistoryModel : PageModel
{
    private readonly AppDbContext _db;
    public OrderHistoryModel(AppDbContext db) => _db = db;

    public List<Order> Orders { get; set; } = new();
    public string? FilterStatus { get; set; }

    public string[] Statuses { get; } = new[]
    {
        "Завершена", "Отклонена", "Оплачено", "Доставка"
    };

    public async Task OnGetAsync(string? status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        FilterStatus = status;

        var q = _db.Orders
            .Include(o => o.Car)
            .Include(o => o.Manager)
            .Where(o => o.UserId == userId && o.IsArchived)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);

        Orders = await q.OrderByDescending(o => o.OrderDate).ToListAsync();
    }
}
