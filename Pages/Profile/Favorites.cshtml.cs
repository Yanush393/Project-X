using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Profile;

[Authorize]
public class FavoritesModel : PageModel
{
    private readonly AppDbContext _db;
    public FavoritesModel(AppDbContext db) => _db = db;

    public List<Favorite> Favorites { get; set; } = new();
    public string? Message { get; set; }

    public async Task<IActionResult> OnGetAsync(string? message)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Message = message;

        Favorites = await _db.Favorites
            .Include(f => f.Car)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.AddedDate)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync(int carId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var carExists = await _db.Cars.AnyAsync(c => c.Id == carId);
        if (!carExists) return RedirectToPage();

        var existing = await _db.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.CarId == carId);

        if (existing == null)
        {
            _db.Favorites.Add(new Favorite { UserId = userId, CarId = carId });
            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Автомобиль добавлен в избранное." });
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int favoriteId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var fav = await _db.Favorites
            .FirstOrDefaultAsync(f => f.Id == favoriteId && f.UserId == userId);

        if (fav != null)
        {
            _db.Favorites.Remove(fav);
            await _db.SaveChangesAsync();
            return RedirectToPage(new { message = "Автомобиль удалён из избранного." });
        }

        return RedirectToPage();
    }
}
