namespace daskoncafe_pos.Services;

using daskoncafe_pos.Models;
using System.Collections.Generic;
using System.Linq;

public class PaymentService
{
    private readonly List<Payment> _payments = new();
    private int _nextPaymentId = 1;

    public Payment ProcessPayment(Order order, string paymentMethod, decimal amount)
    {
        var payment = new Payment
        {
            Id = _nextPaymentId++,
            OrderId = order.Id,
            Order = order,
            Amount = amount,
            PaymentMethod = paymentMethod,
            PaymentDate = DateTime.UtcNow,
            TransactionId = GenerateTransactionId(),
            IsSuccessful = ValidatePayment(amount, order.Total)
        };

        if (payment.IsSuccessful)
        {
            order.IsPaid = true;
            order.PaymentMethod = paymentMethod;
        }

        _payments.Add(payment);
        return payment;
    }

    public Payment? GetPaymentById(int id) => _payments.FirstOrDefault(p => p.Id == id);

    public List<Payment> GetPaymentsByOrderId(int orderId) =>
        _payments.Where(p => p.OrderId == orderId).ToList();

    public List<Payment> GetPaymentsByDate(DateTime date) =>
        _payments.Where(p => p.PaymentDate.Date == date.Date).ToList();

    public decimal GetTotalRevenue(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _payments.Where(p => p.IsSuccessful);

        if (startDate.HasValue)
            query = query.Where(p => p.PaymentDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(p => p.PaymentDate <= endDate.Value);

        return query.Sum(p => p.Amount);
    }

    public Dictionary<string, decimal> GetRevenueByPaymentMethod(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _payments.Where(p => p.IsSuccessful);

        if (startDate.HasValue)
            query = query.Where(p => p.PaymentDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(p => p.PaymentDate <= endDate.Value);

        return query.GroupBy(p => p.PaymentMethod)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));
    }

    private bool ValidatePayment(decimal paidAmount, decimal orderTotal)
    {
        return paidAmount >= orderTotal;
    }

    private string GenerateTransactionId()
    {
        return $"TRX{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }
}
