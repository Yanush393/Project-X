using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AutoMors.Models;

public class User : IdentityUser
{
    [Display(Name = "Полное имя")]
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Дата регистрации")]
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<TestDrive> TestDrives { get; set; } = new List<TestDrive>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
