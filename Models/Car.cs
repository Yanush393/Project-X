using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoMors.Models;

public class Car
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите марку")]
    [Display(Name = "Марка")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите модель")]
    [Display(Name = "Модель")]
    public string Model { get; set; } = string.Empty;

    [Display(Name = "Год")]
    [Range(1990, 2030)]
    public int Year { get; set; }

    [Display(Name = "Цена")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Display(Name = "Двигатель")]
    public string Engine { get; set; } = string.Empty;

    [Display(Name = "Мощность (л.с.)")]
    public int Power { get; set; }

    [Display(Name = "Крутящий момент (Н·м)")]
    public int Torque { get; set; }

    [Display(Name = "Коробка передач")]
    public string Transmission { get; set; } = string.Empty;

    [Display(Name = "Привод")]
    public string DriveType { get; set; } = string.Empty;

    [Display(Name = "Тип кузова")]
    public string BodyType { get; set; } = string.Empty;

    [Display(Name = "Цвет")]
    public string Color { get; set; } = string.Empty;

    [Display(Name = "Пробег (км)")]
    public int Mileage { get; set; }

    [Display(Name = "Дверей")]
    public int Doors { get; set; }

    [Display(Name = "Мест")]
    public int Seats { get; set; }

    [Display(Name = "0-100 км/ч (с)")]
    [Column(TypeName = "decimal(4,1)")]
    public decimal Acceleration { get; set; }

    [Display(Name = "Макс. скорость (км/ч)")]
    public int MaxSpeed { get; set; }

    [Display(Name = "Расход (л/100км)")]
    [Column(TypeName = "decimal(4,1)")]
    public decimal FuelConsumption { get; set; }

    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "URL изображения")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Доступен")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Новый")]
    public bool IsNew { get; set; }

    [Display(Name = "Дата добавления")]
    public DateTime AddedDate { get; set; } = DateTime.UtcNow;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<TestDrive> TestDrives { get; set; } = new List<TestDrive>();
}
