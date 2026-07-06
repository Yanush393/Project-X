using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoMors.Models;

public class Contract
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Display(Name = "Дата создания")]
    public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "Подписан клиентом")]
    public bool IsSignedByClient { get; set; }

    [Display(Name = "Дата подписи клиента")]
    public DateTime? SignedDateClient { get; set; }

    [Display(Name = "Подтверждён менеджером")]
    public bool IsConfirmedByManager { get; set; }

    [Display(Name = "Дата подтверждения")]
    public DateTime? ConfirmedDateManager { get; set; }

    [Display(Name = "Содержание договора")]
    public string Content { get; set; } = string.Empty;

    [ForeignKey(nameof(OrderId))]
    public Order? Order { get; set; }
}
