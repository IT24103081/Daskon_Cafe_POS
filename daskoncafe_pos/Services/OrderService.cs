namespace daskoncafe_pos.Services;

using daskoncafe_pos.Models;
using System.Collections.Generic;
using System.Linq;

public class OrderService
{
    private readonly List<Order> _orders = new();
    private int _nextOrderId = 1;
    private int _nextOrderNumber = 1000;

    public Order CreateOrder(int? tableNumber = null)
    {
        var order = new Order
        {
            Id = _nextOrderId++,
            OrderNumber = $"ORD{_nextOrderNumber++}",
            TableNumber = tableNumber,
            CreatedAt = DateTime.UtcNow
        };

        _orders.Add(order);
        return order;
    }

    public Order? GetOrderById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public List<Order> GetActiveOrders() =>
        _orders.Where(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled).ToList();

    public List<Order> GetCompletedOrders() =>
        _orders.Where(o => o.Status == OrderStatus.Completed).ToList();

    public void AddItemToOrder(Order order, MenuItem item, int quantity, string specialInstructions = "")
    {
        var orderItem = new OrderItem
        {
            MenuItemId = item.Id,
            MenuItem = item,
            Quantity = quantity,
            UnitPrice = item.Price ?? 0m,
            SpecialInstructions = specialInstructions
        };

        order.Items.Add(orderItem);
        CalculateOrderTotal(order);
    }

    public void RemoveItemFromOrder(Order order, int orderItemId)
    {
        var item = order.Items.FirstOrDefault(i => i.Id == orderItemId);
        if (item != null)
        {
            order.Items.Remove(item);
            CalculateOrderTotal(order);
        }
    }

    public void UpdateOrderItemQuantity(Order order, int orderItemId, int newQuantity)
    {
        var item = order.Items.FirstOrDefault(i => i.Id == orderItemId);
        if (item != null)
        {
            item.Quantity = newQuantity;
            CalculateOrderTotal(order);
        }
    }

    public void CalculateOrderTotal(Order order, decimal taxRate = 0.08m, decimal discount = 0)
    {
        order.SubTotal = order.Items.Sum(i => i.Subtotal);
        order.DiscountAmount = discount;
        order.TaxAmount = (order.SubTotal - discount) * taxRate;
        order.Total = order.SubTotal + order.TaxAmount - discount;
    }

    public void UpdateOrderStatus(Order order, OrderStatus newStatus)
    {
        order.Status = newStatus;
        if (newStatus == OrderStatus.Completed)
        {
            order.CompletedAt = DateTime.UtcNow;
        }
    }

    public bool CompleteOrder(int orderId)
    {
        var order = GetOrderById(orderId);
        if (order == null) return false;

        UpdateOrderStatus(order, OrderStatus.Completed);
        return true;
    }

    public List<Order> GetOrdersByDateRange(DateTime startDate, DateTime endDate) =>
        _orders.Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate).ToList();
}
