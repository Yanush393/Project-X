using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Manager;

[Authorize(Roles = "Manager,Admin")]
public class TestDrivesModel : PageModel
{
    private readonly AppDbContext _db;
    public TestDrivesModel(AppDbContext db) => _db = db;

    public List<TestDrive> TestDrives { get; set; } = new();

    public async Task OnGetAsync()
    {
        TestDrives = await _db.TestDrives
            .Include(t => t.User).Include(t => t.Car)
            .OrderByDescending(t => t.RequestDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostUpdateAsync(int testDriveId, string newStatus)
    {
        var td = await _db.TestDrives.FindAsync(testDriveId);
        if (td != null)
        {
            td.Status = newStatus;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCompleteAsync(int testDriveId)
    {
        var td = await _db.TestDrives.FindAsync(testDriveId);
        if (td != null)
        {
            td.Status = "Завершено";
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
