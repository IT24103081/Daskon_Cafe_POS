using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace daskoncafe_pos.Models;

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [ForeignKey("OrderId")]
    public Order? Order { get; set; }

    [Required]
    public int MenuItemId { get; set; }

    [ForeignKey("MenuItemId")]
    public MenuItem? MenuItem { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public decimal Subtotal => Quantity * UnitPrice;

    [MaxLength(500)]
    public string SpecialInstructions { get; set; } = string.Empty;

    // Comma-separated extra item ids stored temporarily (not ideal for complex queries but sufficient for POS use)
    public string ExtraItemIds { get; set; } = string.Empty;

    [NotMapped]
    public List<int> Extras
    {
        get => string.IsNullOrWhiteSpace(ExtraItemIds) ? new List<int>() : ExtraItemIds.Split(',').Select(s => int.TryParse(s, out var v) ? v : -1).Where(i => i > 0).ToList();
        set => ExtraItemIds = value != null ? string.Join(',', value) : string.Empty;
    }
}
