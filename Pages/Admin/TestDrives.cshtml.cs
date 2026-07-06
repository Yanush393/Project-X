using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Admin;

[Authorize(Roles = "Admin")]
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
}
