using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Admin;

[Authorize(Roles = "Admin")]
public class OrdersModel : PageModel
{
    private readonly AppDbContext _db;
    public OrdersModel(AppDbContext db) => _db = db;

    public List<Order> Orders { get; set; } = new();
    public string? FilterStatus { get; set; }
    public string? Message { get; set; }
    public Order? EditingOrder { get; set; }

    public string[] Statuses { get; } = new[]
    {
        "Новая", "В обработке", "Требует уточнения", "Одобрена",
        "Договор создан", "Договор подписан клиентом", "Договор подтверждён",
        "Клиент предлагает дату", "Назначена встреча",
        "Ожидает оплаты", "Ожидает подтверждения оплаты", "Оплачено",
        "Доставка", "Завершена", "Отклонена"
    };

    public async Task OnGetAsync(string? status, string? message)
    {
        FilterStatus = status;
        Message = message;
        var q = _db.Orders
            .Include(o => o.User).Include(o => o.Car).Include(o => o.Manager)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);
        Orders = await q.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int orderId)
    {
        var order = await _db.Orders.Include(o => o.Contract).FirstOrDefaultAsync(o => o.Id == orderId);
        if (order != null)
        {
            if (order.Contract != null)
                _db.Contracts.Remove(order.Contract);
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { message = "Заказ удалён." });
    }

    public async Task<IActionResult> OnGetEditAsync(int id)
    {
        EditingOrder = await _db.Orders
            .Include(o => o.User).Include(o => o.Car).Include(o => o.Manager)
            .FirstOrDefaultAsync(o => o.Id == id);
        var q = _db.Orders.Include(o => o.User).Include(o => o.Car).Include(o => o.Manager).AsQueryable();
        if (!string.IsNullOrWhiteSpace(FilterStatus))
            q = q.Where(o => o.Status == FilterStatus);
        Orders = await q.OrderByDescending(o => o.OrderDate).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync(int id, string status, decimal totalPrice, string managerNotes)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order != null)
        {
            order.Status = status;
            order.TotalPrice = totalPrice;
            order.ManagerNotes = managerNotes;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { message = "Заказ обновлён." });
    }

    public async Task<IActionResult> OnPostArchiveAsync(int orderId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order != null)
        {
            order.IsArchived = true;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { message = "Заказ перенесён в историю." });
    }
}
