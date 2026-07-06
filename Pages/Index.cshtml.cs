using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Car> PopularCars { get; set; } = new();

    public async Task OnGetAsync()
    {
        var available = await _db.Cars
            .Where(c => c.IsAvailable)
            .ToListAsync();
        PopularCars = available
            .OrderByDescending(c => c.Price)
            .Take(6)
            .ToList();
    }
}
