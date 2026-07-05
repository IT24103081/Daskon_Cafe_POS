using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace daskoncafe_pos.Models;

public class MenuItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public decimal? Price { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;

    public string ImagePath { get; set; } = string.Empty;

    public int? PrepTime { get; set; } // in minutes

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Comma-separated extra item ids that can be pre-attached to this menu item
    public string ExtraItemIds { get; set; } = string.Empty;

    [NotMapped]
    public List<int> Extras
    {
        get => string.IsNullOrWhiteSpace(ExtraItemIds) ? new List<int>() : ExtraItemIds.Split(',').Select(s => int.TryParse(s, out var v) ? v : -1).Where(i => i > 0).ToList();
        set => ExtraItemIds = value != null ? string.Join(',', value) : string.Empty;
    }
}
