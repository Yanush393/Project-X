using AutoMors.Data;
using AutoMors.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoMors.Pages.Admin;

[Authorize(Roles = "Admin")]
public class CarsModel : PageModel
{
    private readonly AppDbContext _db;
    public CarsModel(AppDbContext db) => _db = db;

    public List<Car> Cars { get; set; } = new();
    public Car? EditingCar { get; set; }
    public bool IsNewCar { get; set; }

    public async Task OnGetAsync()
    {
        Cars = await _db.Cars.OrderByDescending(c => c.AddedDate).ToListAsync();
    }

    public async Task OnGetCreateAsync()
    {
        EditingCar = new Car();
        IsNewCar = true;
        Cars = await _db.Cars.OrderByDescending(c => c.AddedDate).ToListAsync();
    }

    public async Task OnGetEditAsync(int id)
    {
        EditingCar = await _db.Cars.FindAsync(id);
        Cars = await _db.Cars.OrderByDescending(c => c.AddedDate).ToListAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync(Car car)
    {
        if (car.Id == 0)
        {
            car.AddedDate = DateTime.UtcNow;
            _db.Cars.Add(car);
        }
        else
        {
            var existing = await _db.Cars.FindAsync(car.Id);
            if (existing != null)
            {
                existing.Brand = car.Brand;
                existing.Model = car.Model;
                existing.Year = car.Year;
                existing.Price = car.Price;
                existing.Engine = car.Engine;
                existing.Power = car.Power;
                existing.Torque = car.Torque;
                existing.Transmission = car.Transmission;
                existing.DriveType = car.DriveType;
                existing.BodyType = car.BodyType;
                existing.Color = car.Color;
                existing.Mileage = car.Mileage;
                existing.Doors = car.Doors;
                existing.Seats = car.Seats;
                existing.Acceleration = car.Acceleration;
                existing.MaxSpeed = car.MaxSpeed;
                existing.FuelConsumption = car.FuelConsumption;
                existing.Description = car.Description;
                existing.ImageUrl = car.ImageUrl;
                existing.IsAvailable = car.IsAvailable;
                existing.IsNew = car.IsNew;
            }
        }
        await _db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int carId)
    {
        var car = await _db.Cars.FindAsync(carId);
        if (car != null)
        {
            car.IsAvailable = !car.IsAvailable;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int carId)
    {
        var car = await _db.Cars.FindAsync(carId);
        if (car != null)
        {
            _db.Cars.Remove(car);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
