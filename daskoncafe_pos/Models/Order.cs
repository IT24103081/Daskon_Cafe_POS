using System.ComponentModel.DataAnnotations;

namespace daskoncafe_pos.Models;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    Ready,
    Served,
    Completed,
    Cancelled
}

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public int? TableNumber { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Required]
    public decimal SubTotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    [Required]
    public decimal Total { get; set; }

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    public bool IsPaid { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;
}
