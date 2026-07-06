using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Profile;

[Authorize]
public class OrdersModel : PageModel
{
    private readonly AppDbContext _db;
    public OrdersModel(AppDbContext db) => _db = db;

    public List<Order> Orders { get; set; } = new();
    public bool OrderCreated { get; set; }
    public string? Message { get; set; }
    public Dictionary<int, List<OrderMessage>> OrderMessages { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string? message)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Message = message;

        Orders = await _db.Orders
            .Include(o => o.Car)
            .Include(o => o.Manager)
            .Where(o => o.UserId == userId && !o.IsArchived)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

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

        return Page();
    }

    public async Task<IActionResult> OnPostCreateOrderAsync(int carId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var existing = await _db.Orders
            .FirstOrDefaultAsync(o => o.UserId == userId && o.CarId == carId && o.Status == "Новая");

        if (existing == null)
        {
            var car = await _db.Cars.FindAsync(carId);
            if (car != null)
            {
                var order = new Order
                {
                    UserId = userId,
                    CarId = car.Id,
                    TotalPrice = car.Price,
                    Status = "Новая",
                    OrderDate = DateTime.UtcNow
                };
                _db.Orders.Add(order);
                await _db.SaveChangesAsync();
                OrderCreated = true;
            }
        }

        Orders = await _db.Orders
            .Include(o => o.Car)
            .Include(o => o.Manager)
            .Where(o => o.UserId == userId && !o.IsArchived)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostPayAsync(int orderId, string paymentMethod,
        string? cardNumber, string? cardExpiry, string? cardHolder)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order != null && order.Status == "Ожидает оплаты")
        {
            order.PaymentMethod = paymentMethod;
            order.PaymentDate = DateTime.UtcNow;

            if (paymentMethod == "Банковская карта")
            {
                if (string.IsNullOrWhiteSpace(cardNumber) || string.IsNullOrWhiteSpace(cardExpiry) || string.IsNullOrWhiteSpace(cardHolder))
                    return RedirectToPage(new { message = "Заполните все данные банковской карты." });

                order.CardNumber = cardNumber.Replace(" ", "");
                order.CardExpiry = cardExpiry;
                order.CardHolder = cardHolder;
                order.Status = "Оплачено";
                await _db.SaveChangesAsync();
                return RedirectToPage(new { message = "Оплата банковской картой произведена успешно! Ожидайте подтверждения доставки." });
            }
            else if (paymentMethod == "ЕРИП")
            {
                order.Status = "Оплачено";
                await _db.SaveChangesAsync();
                return RedirectToPage(new { message = "Для оплаты через ЕРИП перейдите в приложение вашего банка → Платежи → ЕРИП → АвтоМорс → Номер заказа: " + orderId + ". Сумма: " + order.TotalPrice.ToString("N0") + " BYN." });
            }
            else if (paymentMethod == "Наличные")
            {
                order.Status = "Ожидает подтверждения оплаты";
                await _db.SaveChangesAsync();
                return RedirectToPage(new { message = "Вы выбрали оплату наличными. Приезжайте в автосалон по адресу: Минск, пр. Независимости, 58 для оплаты." });
            }
        }
        return RedirectToPage(new { message = "Выберите способ оплаты." });
    }

    public async Task<IActionResult> OnPostProposeMeetingAsync(int orderId, DateTime proposedDate, string proposedTime)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order != null && order.Status == "Договор подтверждён")
        {
            order.ProposedMeetingDate = proposedDate;
            order.ProposedMeetingTime = proposedTime;
            order.Status = "Клиент предлагает дату";
            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Дата встречи предложена. Ожидайте подтверждения менеджером." });
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSendMessageAsync(int orderId, string text)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (string.IsNullOrWhiteSpace(text)) return RedirectToPage();

        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        if (order != null)
        {
            var msg = new OrderMessage
            {
                OrderId = orderId,
                SenderId = userId,
                SenderRole = "Client",
                Text = text.Trim(),
                SentAt = DateTime.UtcNow
            };
            _db.OrderMessages.Add(msg);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostConfirmDeliveryAsync(int orderId, string deliveryMethod, string deliveryAddress)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order != null && order.Status == "Доставка")
        {
            order.DeliveryMethod = deliveryMethod;
            order.DeliveryAddress = deliveryAddress;
            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Данные доставки подтверждены!" });
        }
        return RedirectToPage();
    }
}
