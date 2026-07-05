using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace daskoncafe_pos.Models;

public enum InventoryLocation
{
    Warehouse,
    Counter
}

public class InventoryItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int WarehouseQuantity { get; set; }

    [Required]
    public int CounterQuantity { get; set; }

    [Required]
    public int ReorderLevel { get; set; } // Alert when stock falls below this

    [Required]
    public decimal UnitPrice { get; set; }

    [Required]
    [MaxLength(50)]
    public string Unit { get; set; } = "pcs"; // pcs, kg, liter, etc.

    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    [NotMapped]
    public int TotalQuantity => WarehouseQuantity + CounterQuantity;

    [NotMapped]
    public bool IsLowStock => TotalQuantity <= ReorderLevel;
}
