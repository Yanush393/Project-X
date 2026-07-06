using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoMors.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int CarId { get; set; }

    [Display(Name = "Дата заказа")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "Статус")]
    public string Status { get; set; } = "Новая";

    [Display(Name = "Примечания клиента")]
    public string ClientNotes { get; set; } = string.Empty;

    [Display(Name = "Примечания менеджера")]
    public string ManagerNotes { get; set; } = string.Empty;

    [Display(Name = "Менеджер")]
    public string? ManagerId { get; set; }

    [Display(Name = "Сумма")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Способ оплаты")]
    public string PaymentMethod { get; set; } = string.Empty;

    [Display(Name = "Номер карты")]
    public string? CardNumber { get; set; }

    [Display(Name = "Срок действия")]
    public string? CardExpiry { get; set; }

    [Display(Name = "Держатель карты")]
    public string? CardHolder { get; set; }

    [Display(Name = "Дата оплаты")]
    public DateTime? PaymentDate { get; set; }

    [Display(Name = "Способ доставки")]
    public string DeliveryMethod { get; set; } = string.Empty;

    [Display(Name = "Адрес доставки")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Display(Name = "Дата доставки")]
    public DateTime? DeliveryDate { get; set; }

    [Display(Name = "Дата встречи")]
    [DataType(DataType.Date)]
    public DateTime? MeetingDate { get; set; }

    [Display(Name = "Время встречи")]
    public string MeetingTime { get; set; } = string.Empty;

    [Display(Name = "Встреча назначена")]
    public bool IsMeetingScheduled { get; set; }

    [Display(Name = "Предлагаемая дата встречи")]
    [DataType(DataType.Date)]
    public DateTime? ProposedMeetingDate { get; set; }

    [Display(Name = "Предлагаемое время встречи")]
    public string ProposedMeetingTime { get; set; } = string.Empty;

    [Display(Name = "В архиве")]
    public bool IsArchived { get; set; }

    public ICollection<OrderMessage> Messages { get; set; } = new List<OrderMessage>();

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    [ForeignKey(nameof(CarId))]
    public Car? Car { get; set; }

    [ForeignKey(nameof(ManagerId))]
    public User? Manager { get; set; }

    public Contract? Contract { get; set; }
}
