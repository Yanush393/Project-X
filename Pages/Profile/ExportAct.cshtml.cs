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
public class ExportActModel : PageModel
{
    private readonly AppDbContext _db;
    public ExportActModel(AppDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int orderId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders
            .Include(o => o.Car)
            .Include(o => o.User)
            .Include(o => o.Manager)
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
                        col.Item().PaddingTop(20).AlignCenter().Text("АКТ ПРИЁМА-ПЕРЕДАЧИ АВТОМОБИЛЯ").Bold().FontSize(14).FontColor(Colors.Black);
                        col.Item().AlignCenter().PaddingTop(4).Text($"к договору купли-продажи № {order.Id} от {order.Contract?.GeneratedDate.ToString("dd.MM.yyyy") ?? DateTime.UtcNow.ToString("dd.MM.yyyy")}").FontSize(10).FontColor(Colors.Grey.Medium);

                        col.Item().PaddingTop(20);
                        col.Item().Text($"г. Минск                                                          «____» ____________ 2026 г.").FontSize(11);

                        col.Item().PaddingTop(20);
                        col.Item().Text("Настоящий акт составлен о том, что Продавец передал, а Покупатель принял следующий автомобиль:").FontSize(11);

                        col.Item().PaddingTop(15);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Марка и модель:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text($"{order.Car?.Brand} {order.Car?.Model}").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Год выпуска:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text($"{order.Car?.Year}").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Цвет:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(order.Car?.Color ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Двигатель:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(order.Car?.Engine ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Мощность:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text($"{order.Car?.Power} л.с.").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Пробег:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text($"{order.Car?.Mileage} км").FontSize(11);

                            table.Cell().PaddingBottom(8).Text("Стоимость:").Bold().FontSize(12);
                            table.Cell().PaddingBottom(8).Text($"{order.TotalPrice:N0} BYN").Bold().FontSize(12);
                        });

                        col.Item().PaddingTop(20);
                        col.Item().Text("Покупатель претензий к качеству и комплектации автомобиля не имеет. Автомобиль принят в удовлетворительном состоянии.").FontSize(11);

                        col.Item().PaddingTop(10);
                        col.Item().Text("Подписи сторон:").FontSize(11);

                        col.Item().PaddingTop(30);
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Продавец:").FontSize(10);
                                c.Item().Text("АВТОМОЙОРС").FontSize(10);
                                c.Item().PaddingTop(25).Text("___________________").FontSize(10);
                                c.Item().Text("/ " + (order.Manager?.FullName ?? "___________________") + " /").FontSize(9);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Покупатель:").FontSize(10);
                                c.Item().Text(order.User?.FullName ?? "—").FontSize(10);
                                c.Item().PaddingTop(25).Text("___________________").FontSize(10);
                                c.Item().Text("/ " + (order.User?.FullName ?? "___________________") + " /").FontSize(9);
                            });
                        });

                        col.Item().PaddingTop(30);
                        col.Item().AlignCenter().Text("Подпись и печать продавца                    Подпись покупателя").FontSize(9).FontColor(Colors.Grey.Medium);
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
            $"Акт_{order.Id}_{order.Car?.Brand}_{order.Car?.Model}.pdf");
    }
}
