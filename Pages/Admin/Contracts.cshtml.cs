using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Admin;

[Authorize(Roles = "Admin")]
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
}
