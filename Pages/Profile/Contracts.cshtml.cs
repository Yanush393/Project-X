using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Profile;

[Authorize]
public class ContractsModel : PageModel
{
    private readonly AppDbContext _db;
    public ContractsModel(AppDbContext db) => _db = db;

    public List<Contract> Contracts { get; set; } = new();
    public string? Message { get; set; }

    public async Task<IActionResult> OnGetAsync(string? message)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Message = message;

        Contracts = await _db.Contracts
            .Include(c => c.Order)
            .ThenInclude(o => o!.Car)
            .Where(c => c.Order!.UserId == userId)
            .OrderByDescending(c => c.GeneratedDate)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostSignAsync(int contractId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var contract = await _db.Contracts
            .Include(c => c.Order)
            .FirstOrDefaultAsync(c => c.Id == contractId && c.Order!.UserId == userId);

        if (contract != null && !contract.IsSignedByClient)
        {
            contract.IsSignedByClient = true;
            contract.SignedDateClient = DateTime.UtcNow;

            if (contract.Order != null)
                contract.Order.Status = "Договор подписан клиентом";

            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Договор успешно подписан! Ожидайте подтверждения менеджером." });
        }

        return RedirectToPage();
    }
}
