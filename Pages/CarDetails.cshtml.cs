using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AutoMors.Pages;

public class CarDetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public CarDetailsModel(AppDbContext db) => _db = db;

    public Car Car { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car == null) return NotFound();
        Car = car;
        return Page();
    }
}
