namespace daskoncafe_pos.Models;

public class Table
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public int Capacity { get; set; }
    public bool IsOccupied { get; set; }
    public int? CurrentOrderId { get; set; }
    public Order? CurrentOrder { get; set; }
}
