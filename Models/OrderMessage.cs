using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoMors.Models;

public class OrderMessage
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    public string SenderId { get; set; } = string.Empty;

    [Required]
    public string SenderRole { get; set; } = string.Empty;

    [Required]
    public string Text { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; }

    [ForeignKey(nameof(OrderId))]
    public Order? Order { get; set; }

    [ForeignKey(nameof(SenderId))]
    public User? Sender { get; set; }
}
