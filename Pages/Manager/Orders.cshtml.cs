using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Manager;

[Authorize(Roles = "Manager,Admin")]
public class OrdersModel : PageModel
{
    private readonly AppDbContext _db;
    public OrdersModel(AppDbContext db) => _db = db;

    public List<Order> Orders { get; set; } = new();
    public string? FilterStatus { get; set; }
    public string? Message { get; set; }
    public Dictionary<int, List<OrderMessage>> OrderMessages { get; set; } = new();

    public string[] AllStatuses { get; } = new[]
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
        var q = _db.Orders.Include(o => o.User).Include(o => o.Car).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);
        Orders = await q.OrderByDescending(o => o.OrderDate).ToListAsync();

        var orderIds = Orders.Select(o => o.Id).ToList();
        var messages = await _db.OrderMessages
            .Where(m => orderIds.Contains(m.OrderId))
            .Include(m => m.Sender)
            .OrderBy(m => m.SentAt)
            .ToListAsync();

        foreach (var order in Orders)
        {
            OrderMessages[order.Id] = messages.Where(m => m.OrderId == order.Id).ToList();
        }
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(int orderId, string newStatus)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order != null)
        {
            order.Status = newStatus;
            if (newStatus == "В обработке" && order.ManagerId == null)
                order.ManagerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (newStatus == "Ожидает оплаты")
                order.ManagerNotes = "Договор подтверждён. Ожидаем оплату.";
            if (newStatus == "Доставка")
                order.ManagerNotes = "Оплата получена. Автомобиль передан в доставку.";
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAssignAsync(int orderId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order != null && order.ManagerId == null)
        {
            order.ManagerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            order.Status = "В обработке";
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreateContractAsync(int orderId)
    {
        var order = await _db.Orders
            .Include(o => o.Car)
            .Include(o => o.User)
            .Include(o => o.Contract)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order != null && order.Status == "Одобрена" && order.Contract == null)
        {
            var contractContent = $@"
<h2>ДОГОВОР КУПЛИ-ПРОДАЖИ АВТОМОБИЛЯ</h2>
<p><strong>№ {orderId}</strong> от {DateTime.UtcNow:dd.MM.yyyy}</p>
<table>
<tr><th>Параметр</th><th>Значение</th></tr>
<tr><td>Покупатель</td><td>{order.User?.FullName}</td></tr>
<tr><td>Email</td><td>{order.User?.Email}</td></tr>
<tr><td>Автомобиль</td><td>{order.Car?.Brand} {order.Car?.Model} {order.Car?.Year}</td></tr>
<tr><td>Цена</td><td>{order.TotalPrice:N0} BYN</td></tr>
<tr><td>Двигатель</td><td>{order.Car?.Engine}</td></tr>
<tr><td>Мощность</td><td>{order.Car?.Power} л.с.</td></tr>
<tr><td>Пробег</td><td>{order.Car?.Mileage} км</td></tr>
</table>
<p><strong>Сумма покупки:</strong> {order.TotalPrice:N0} BYN</p>
<p><strong>Условия:</strong></p>
<ol>
<li>Продавец передаёт, а Покупатель принимает автомобиль, указанный выше.</li>
<li>Сумма сделки составляет {order.TotalPrice:N0} белорусских рублей.</li>
<li>Автомобиль передаётся в технически исправном состоянии.</li>
<li>Оплата производится после подписания договора обеими сторонами.</li>
</ol>
<p><strong>Подписи сторон:</strong></p>
<p>Продавец: _________________ &nbsp;&nbsp; Покупатель: {order.User?.FullName} _________________</p>";

            var contract = new Contract
            {
                OrderId = orderId,
                GeneratedDate = DateTime.UtcNow,
                Content = contractContent,
                IsSignedByClient = false,
                IsConfirmedByManager = false
            };
            _db.Contracts.Add(contract);
            order.Status = "Договор создан";
            order.ManagerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostScheduleMeetingAsync(int orderId, DateTime meetingDate, string meetingTime)
    {
        var order = await _db.Orders.Include(o => o.Car).FirstOrDefaultAsync(o => o.Id == orderId);
        if (order != null && (order.Status == "Договор подтверждён" || order.Status == "Клиент предлагает дату"))
        {
            order.Status = "Назначена встреча";
            order.MeetingDate = meetingDate;
            order.MeetingTime = meetingTime;
            order.IsMeetingScheduled = true;
            order.ManagerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (order.Car != null)
                order.Car.IsAvailable = false;

            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Встреча назначена. Автомобиль заблокирован." });
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostConfirmClientDateAsync(int orderId)
    {
        var order = await _db.Orders.Include(o => o.Car).FirstOrDefaultAsync(o => o.Id == orderId);
        if (order != null && order.Status == "Клиент предлагает дату" && order.ProposedMeetingDate.HasValue)
        {
            order.Status = "Назначена встреча";
            order.MeetingDate = order.ProposedMeetingDate;
            order.MeetingTime = order.ProposedMeetingTime;
            order.IsMeetingScheduled = true;
            order.ManagerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (order.Car != null)
                order.Car.IsAvailable = false;

            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Дата встречи подтверждена. Автомобиль заблокирован." });
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSendMessageAsync(int orderId, string text)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (string.IsNullOrWhiteSpace(text)) return RedirectToPage();

        var order = await _db.Orders.FindAsync(orderId);
        if (order != null)
        {
            var msg = new OrderMessage
            {
                OrderId = orderId,
                SenderId = userId,
                SenderRole = "Manager",
                Text = text.Trim(),
                SentAt = DateTime.UtcNow
            };
            _db.OrderMessages.Add(msg);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRequestClarificationAsync(int orderId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order != null && order.Status != "Требует уточнения")
        {
            order.Status = "Требует уточнения";
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { message = "Запрос уточнения отправлен клиенту." });
    }
}
