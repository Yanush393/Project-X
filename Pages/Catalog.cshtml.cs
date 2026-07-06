using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages;

public class CatalogModel : PageModel
{
    private readonly AppDbContext _db;
    public CatalogModel(AppDbContext db) => _db = db;

    public List<Car> Cars { get; set; } = new();
    public List<string> Brands { get; set; } = new();
    public List<string> BodyTypes { get; set; } = new();
    public List<string> DriveTypes { get; set; } = new();

    [BindProperty(SupportsGet = true)] public string? FilterBrand { get; set; }
    [BindProperty(SupportsGet = true)] public string? FilterBodyType { get; set; }
    [BindProperty(SupportsGet = true)] public string? FilterDriveType { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? FilterPriceFrom { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? FilterPriceTo { get; set; }
    [BindProperty(SupportsGet = true)] public int? FilterYearFrom { get; set; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        Brands = await _db.Cars.Select(c => c.Brand).Distinct().OrderBy(b => b).ToListAsync();
        BodyTypes = await _db.Cars.Select(c => c.BodyType).Distinct().OrderBy(b => b).ToListAsync();
        DriveTypes = await _db.Cars.Select(c => c.DriveType).Distinct().OrderBy(d => d).ToListAsync();

        var q = _db.Cars.Where(c => c.IsAvailable).AsQueryable();

        if (!string.IsNullOrWhiteSpace(FilterBrand))
            q = q.Where(c => c.Brand == FilterBrand);
        if (!string.IsNullOrWhiteSpace(FilterBodyType))
            q = q.Where(c => c.BodyType == FilterBodyType);
        if (!string.IsNullOrWhiteSpace(FilterDriveType))
            q = q.Where(c => c.DriveType == FilterDriveType);
        if (FilterPriceFrom.HasValue)
            q = q.Where(c => c.Price >= FilterPriceFrom.Value);
        if (FilterPriceTo.HasValue)
            q = q.Where(c => c.Price <= FilterPriceTo.Value);
        if (FilterYearFrom.HasValue)
            q = q.Where(c => c.Year >= FilterYearFrom.Value);
        if (!string.IsNullOrWhiteSpace(Search))
            q = q.Where(c => (c.Brand + " " + c.Model).Contains(Search));

        Cars = await q.OrderByDescending(c => c.AddedDate).ToListAsync();
    }
}
