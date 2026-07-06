using AutoMors.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Admin;

[Authorize(Roles = "Admin")]
public class DashboardModel : PageModel
{
    private readonly AppDbContext _db;
    public DashboardModel(AppDbContext db) => _db = db;

    public int TotalUsers { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalSold { get; set; }
    public int OrdersToday { get; set; }
    public int TotalCars { get; set; }
    public int AvailableCars { get; set; }
    public int TotalTestDrives { get; set; }
    public int TotalContracts { get; set; }
    public List<MonthSales> MonthlySales { get; set; } = new();

    public class MonthSales
    {
        public string Month { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public async Task OnGetAsync()
    {
        TotalUsers = await _db.Users.CountAsync();
        TotalOrders = await _db.Orders.CountAsync();

        var soldOrders = await _db.Orders
            .Where(o => o.Status == "Завершена" || o.Status == "Оплачено" || o.Status == "Доставка")
            .ToListAsync();
        TotalSold = soldOrders.Sum(o => o.TotalPrice);

        OrdersToday = await _db.Orders.CountAsync(o => o.OrderDate.Date == DateTime.UtcNow.Date);
        TotalCars = await _db.Cars.CountAsync();
        AvailableCars = await _db.Cars.CountAsync(c => c.IsAvailable);
        TotalTestDrives = await _db.TestDrives.CountAsync();
        TotalContracts = await _db.Contracts.CountAsync();

        var allOrders = await _db.Orders.ToListAsync();
        var now = DateTime.UtcNow;
        MonthlySales = Enumerable.Range(0, 12)
            .Select(i => now.AddMonths(-11 + i))
            .Select(d => new MonthSales
            {
                Month = d.ToString("MMM"),
                Amount = allOrders
                    .Where(o => o.OrderDate.Year == d.Year && o.OrderDate.Month == d.Month)
                    .Sum(o => o.TotalPrice)
            })
            .ToList();
    }
}
