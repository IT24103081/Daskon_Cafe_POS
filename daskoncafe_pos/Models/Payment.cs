namespace daskoncafe_pos.Models;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // Cash, Card, Digital
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string TransactionId { get; set; } = string.Empty;
    public bool IsSuccessful { get; set; }
}
