using System.Security.Claims;
using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Profile;

[Authorize]
public class TestDrivesModel : PageModel
{
    private readonly AppDbContext _db;
    public TestDrivesModel(AppDbContext db) => _db = db;

    public List<TestDrive> TestDrives { get; set; } = new();
    public bool ShowForm { get; set; }
    public bool RequestCreated { get; set; }
    public bool DuplicateError { get; set; }
    public Car? SelectedCar { get; set; }
    public List<string> BookedTimes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? carId, string? action)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        if (carId.HasValue && action == "request")
        {
            SelectedCar = await _db.Cars.FindAsync(carId.Value);
            ShowForm = SelectedCar != null;
            if (ShowForm)
            {
                var today = DateTime.UtcNow.Date;
                BookedTimes = await _db.TestDrives
                    .Where(t => t.CarId == carId.Value && t.PreferredDate >= today && t.Status != "Отменено")
                    .Select(t => t.PreferredDate.Date.ToString("yyyy-MM-dd") + "|" + t.PreferredTime)
                    .ToListAsync();
            }
        }

        TestDrives = await _db.TestDrives
            .Include(t => t.Car)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.RequestDate)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int carId, DateTime preferredDate, string preferredTime)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var existing = await _db.TestDrives
            .FirstOrDefaultAsync(t => t.CarId == carId
                && t.PreferredDate.Date == preferredDate.Date
                && t.PreferredTime == preferredTime
                && t.Status != "Отменено");

        if (existing != null)
        {
            DuplicateError = true;
            SelectedCar = await _db.Cars.FindAsync(carId);
            ShowForm = SelectedCar != null;
        }
        else
        {
            var td = new TestDrive
            {
                UserId = userId,
                CarId = carId,
                PreferredDate = preferredDate,
                PreferredTime = preferredTime,
                Status = "Ожидает подтверждения",
                RequestDate = DateTime.UtcNow
            };
            _db.TestDrives.Add(td);
            await _db.SaveChangesAsync();
            RequestCreated = true;
        }

        TestDrives = await _db.TestDrives
            .Include(t => t.Car)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.RequestDate)
            .ToListAsync();

        return Page();
    }
}
