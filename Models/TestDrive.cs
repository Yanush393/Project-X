using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoMors.Models;

public class TestDrive
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int CarId { get; set; }

    [Display(Name = "Дата запроса")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "Желаемая дата")]
    [DataType(DataType.Date)]
    public DateTime PreferredDate { get; set; }

    [Display(Name = "Желаемое время")]
    public string PreferredTime { get; set; } = string.Empty;

    [Display(Name = "Статус")]
    public string Status { get; set; } = "Ожидает подтверждения";

    [Display(Name = "Заметки менеджера")]
    public string ManagerNotes { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    [ForeignKey(nameof(CarId))]
    public Car? Car { get; set; }
}
