using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AutoMors.Pages.Profile;

[Authorize]
public class ExportReceiptModel : PageModel
{
    private readonly AppDbContext _db;
    public ExportReceiptModel(AppDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int orderId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders
            .Include(o => o.Car)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null) return NotFound();

        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(50);
                page.MarginVertical(40);

                page.Header().Element(header =>
                {
                    header.Column(col =>
                    {
                        col.Item().AlignCenter().Text("АВТОМОЙОРС").Bold().FontSize(18).FontColor(Colors.Black);
                        col.Item().AlignCenter().Text("Премиум автосалон").FontSize(11).FontColor(Colors.Grey.Medium);
                        col.Item().AlignCenter().PaddingTop(2).Text("Минск, пр. Независимости, 58 · +375 (29) 123-45-67").FontSize(9).FontColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(10).AlignCenter().LineHorizontal(1).LineColor(Colors.Grey.Medium);
                    });
                });

                page.Content().Element(content =>
                {
                    content.Column(col =>
                    {
                        col.Item().PaddingTop(20).AlignCenter().Text("КВИТАНЦИЯ ОБ ОПЛАТЕ").Bold().FontSize(16).FontColor(Colors.Black);
                        col.Item().AlignCenter().PaddingTop(4).Text($"№ {order.Id} от {order.PaymentDate?.ToString("dd.MM.yyyy") ?? DateTime.UtcNow.ToString("dd.MM.yyyy")}").FontSize(11).FontColor(Colors.Grey.Medium);

                        col.Item().PaddingTop(20);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Покупатель:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(order.User?.FullName ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Email:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(order.User?.Email ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Автомобиль:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text($"{order.Car?.Brand} {order.Car?.Model} {order.Car?.Year}").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Цвет:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(order.Car?.Color ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Способ оплаты:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(order.PaymentMethod ?? "—").FontSize(11);

                            table.Cell().PaddingBottom(8).Text("Сумма к оплате:").Bold().FontSize(13);
                            table.Cell().PaddingBottom(8).Text($"{order.TotalPrice:N0} BYN").Bold().FontSize(13);
                        });

                        col.Item().PaddingTop(30);

                        col.Item().Text("Основание: Договор купли-продажи автомобиля № " + order.Id + " от " + (order.PaymentDate?.ToString("dd.MM.yyyy") ?? DateTime.UtcNow.ToString("dd.MM.yyyy"))).FontSize(10).FontColor(Colors.Grey.Medium);

                        col.Item().PaddingTop(40);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Подпись покупателя:").FontSize(10);
                                c.Item().PaddingTop(30).Text("___________________").FontSize(10);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Подпись кассира:").FontSize(10);
                                c.Item().PaddingTop(30).Text("___________________").FontSize(10);
                            });
                        });

                        col.Item().PaddingTop(30);
                        col.Item().AlignCenter().Text("Оплата произведена. Спасибо за покупку!").FontSize(10).FontColor(Colors.Grey.Medium);
                    });
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Страница ").FontSize(9);
                    text.CurrentPageNumber().FontSize(9);
                    text.Span(" из ").FontSize(9);
                    text.TotalPages().FontSize(9);
                });
            });
        });

        var stream = new MemoryStream();
        document.GeneratePdf(stream);
        stream.Position = 0;

        return File(stream.ToArray(), "application/pdf",
            $"Квитанция_{order.Id}_{order.Car?.Brand}_{order.Car?.Model}.pdf");
    }
}
