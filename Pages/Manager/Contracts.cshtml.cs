using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Manager;

[Authorize(Roles = "Manager,Admin")]
public class ContractsModel : PageModel
{
    private readonly AppDbContext _db;
    public ContractsModel(AppDbContext db) => _db = db;

    public List<Contract> Contracts { get; set; } = new();

    public async Task OnGetAsync()
    {
        Contracts = await _db.Contracts
            .Include(c => c.Order).ThenInclude(o => o!.User)
            .Include(c => c.Order).ThenInclude(o => o!.Car)
            .OrderByDescending(c => c.GeneratedDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostConfirmAsync(int contractId)
    {
        var contract = await _db.Contracts.FindAsync(contractId);
        if (contract != null && !contract.IsConfirmedByManager)
        {
            contract.IsConfirmedByManager = true;
            contract.ConfirmedDateManager = DateTime.UtcNow;

            var order = await _db.Orders.FindAsync(contract.OrderId);
            if (order != null)
            {
                order.Status = "Договор подтверждён";
                order.ManagerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
