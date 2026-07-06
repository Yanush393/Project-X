using System.Security.Claims;
using System.Text;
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
public class ExportContractModel : PageModel
{
    private readonly AppDbContext _db;
    public ExportContractModel(AppDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int contractId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var contract = await _db.Contracts
            .Include(c => c.Order)
            .ThenInclude(o => o!.Car)
            .Include(c => c.Order)
            .ThenInclude(o => o!.User)
            .FirstOrDefaultAsync(c => c.Id == contractId && c.Order!.UserId == userId);

        if (contract == null || contract.Order == null)
            return NotFound();

        var order = contract.Order;
        var car = order.Car;
        var user = order.User;

        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(40);
                page.MarginVertical(40);

                page.Header().Element(header =>
                {
                    header.Column(col =>
                    {
                        col.Item().AlignCenter().Text("ДОГОВОР КУПЛИ-ПРОДАЖИ АВТОМОБИЛЯ")
                            .Bold().FontSize(16).FontColor(Colors.Black);
                        col.Item().AlignCenter().PaddingTop(5).Text($"№ {contract.Id} от {contract.GeneratedDate:dd.MM.yyyy}")
                            .FontSize(12).FontColor(Colors.Grey.Medium);
                    });
                });

                page.Content().Element(content =>
                {
                    content.Column(col =>
                    {
                        col.Item().PaddingBottom(10).Text($"Покупатель: {user?.FullName}").FontSize(12);
                        col.Item().PaddingBottom(10).Text($"Email: {user?.Email}").FontSize(12);
                        col.Item().PaddingBottom(20);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Cell().Text("Параметр").Bold();
                            table.Cell().Text("Значение").Bold();

                            table.Cell().Text("Автомобиль");
                            table.Cell().Text($"{car?.Brand} {car?.Model} {car?.Year}");

                            table.Cell().Text("Цена");
                            table.Cell().Text($"{order.TotalPrice:N0} BYN");

                            table.Cell().Text("Цвет");
                            table.Cell().Text(car?.Color ?? "—");

                            table.Cell().Text("Двигатель");
                            table.Cell().Text(car?.Engine ?? "—");

                            table.Cell().Text("Мощность");
                            table.Cell().Text($"{car?.Power} л.с.");
                        });

                        col.Item().PaddingBottom(20);

                        col.Item().Text("УСЛОВИЯ:").Bold().FontSize(12);
                        col.Item().PaddingBottom(5);
                        col.Item().Text("1. Продавец передаёт, а Покупатель принимает автомобиль в соответствии с настоящим договором.").FontSize(11);
                        col.Item().Text($"2. Сумма сделки составляет {order.TotalPrice:N0} белорусских рублей.").FontSize(11);
                        col.Item().Text("3. Оплата производится после подписания договора обеими сторонами.").FontSize(11);
                        col.Item().Text($"4. Способ оплаты: {order.PaymentMethod}.").FontSize(11);
                        col.Item().Text("5. Автомобиль передаётся покупателю в течение 3 рабочих дней после оплаты.").FontSize(11);

                        col.Item().PaddingBottom(40);

                        col.Item().Text($"Дата: {contract.GeneratedDate:dd.MM.yyyy}").FontSize(11);
                        col.Item().PaddingBottom(10);
                        col.Item().Text("Подпись покупателя: ___________________").FontSize(11);
                        col.Item().PaddingBottom(10);
                        col.Item().Text("Подпись продавца:    ___________________").FontSize(11);
                    });
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Страница ").FontSize(10);
                    text.CurrentPageNumber().FontSize(10);
                    text.Span(" из ").FontSize(10);
                    text.TotalPages().FontSize(10);
                });
            });
        });

        var stream = new MemoryStream();
        document.GeneratePdf(stream);
        stream.Position = 0;

        return File(stream.ToArray(), "application/pdf",
            $"Договор_{contract.Id}_{order.Car?.Brand}_{order.Car?.Model}.pdf");
    }
}
