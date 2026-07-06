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
public class ExportTestDriveModel : PageModel
{
    private readonly AppDbContext _db;
    public ExportTestDriveModel(AppDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int testDriveId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var td = await _db.TestDrives
            .Include(t => t.Car)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == testDriveId && t.UserId == userId);

        if (td == null) return NotFound();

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
                        col.Item().PaddingTop(20).AlignCenter().Text("ЗАЯВКА НА ТЕСТ-ДРАЙВ").Bold().FontSize(16).FontColor(Colors.Black);
                        col.Item().AlignCenter().PaddingTop(4).Text($"№ {td.Id} от {td.RequestDate:dd.MM.yyyy}").FontSize(11).FontColor(Colors.Grey.Medium);

                        col.Item().PaddingTop(25);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Клиент:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(td.User?.FullName ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Email:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(td.User?.Email ?? "—").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Автомобиль:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text($"{td.Car?.Brand} {td.Car?.Model} {td.Car?.Year}").FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Желаемая дата:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(td.PreferredDate.ToString("dd.MM.yyyy")).FontSize(11);

                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text("Желаемое время:").FontSize(11);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingBottom(8).Text(td.PreferredTime ?? "—").FontSize(11);

                            table.Cell().PaddingBottom(8).Text("Статус:").Bold().FontSize(11);
                            table.Cell().PaddingBottom(8).Text(td.Status ?? "—").FontSize(11);
                        });

                        col.Item().PaddingTop(25);
                        col.Item().Text("Правила прохождения тест-драйва:").Bold().FontSize(11);
                        col.Item().PaddingTop(8);
                        col.Item().Text("1. Необходимо иметь при себе водительское удостоверение.").FontSize(10);
                        col.Item().Text("2. Тест-драйв проводится на территории автосалона и прилегающих дорогах.").FontSize(10);
                        col.Item().Text("3. Максимальная длительность тест-драйва — 30 минут.").FontSize(10);
                        col.Item().Text("4. Клиент несёт ответственность за соблюдение ПДД.").FontSize(10);
                        col.Item().Text("5. В случае ДТП по вине клиента, клиент возмещает ущерб.").FontSize(10);

                        col.Item().PaddingTop(40);
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Подпись клиента:").FontSize(10);
                                c.Item().PaddingTop(25).Text("___________________").FontSize(10);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Подпись менеджера:").FontSize(10);
                                c.Item().PaddingTop(25).Text("___________________").FontSize(10);
                            });
                        });

                        col.Item().PaddingTop(20);
                        col.Item().AlignCenter().Text("Срок действия заявки — 7 календарных дней с даты выдачи.").FontSize(9).FontColor(Colors.Grey.Medium);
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
            $"Заявка_тест_драйв_{td.Id}_{td.Car?.Brand}_{td.Car?.Model}.pdf");
    }
}
