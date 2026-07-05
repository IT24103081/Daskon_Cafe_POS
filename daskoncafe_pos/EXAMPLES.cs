/*
RESTAURANT POS SYSTEM - USAGE EXAMPLES
======================================

This file contains code examples showing how to use the POS system services.
These are reference examples only and should be adapted for your specific needs.


EXAMPLE 1: Creating a Complete Order with Payment
==================================================

var menuService = new MenuService();
var orderService = new OrderService();
var paymentService = new PaymentService();
var tableService = new TableService(10);

// Step 1: Get available table
var availableTables = tableService.GetAvailableTables();
Console.WriteLine($"Available tables: {availableTables.Count}");

// Step 2: Create order for table 3
var order = orderService.CreateOrder(tableNumber: 3);
tableService.OccupyTable(3, order);
Console.WriteLine($"Order created: {order.OrderNumber}");

// Step 3: Get menu items and add to order
var coffeeItems = menuService.GetItemsByCategory("Coffee");
var latte = coffeeItems.FirstOrDefault(m => m.Name == "Latte");
if (latte != null)
{
    orderService.AddItemToOrder(order, latte, quantity: 2, specialInstructions: "Extra hot");
}

// Step 4: Calculate totals (8% tax, no discount)
orderService.CalculateOrderTotal(order, taxRate: 0.08m, discount: 0);
Console.WriteLine($"Order Total: {CurrencyFormatter.Format(order.Total)}");

// Step 5: Process payment
var payment = paymentService.ProcessPayment(order, paymentMethod: "Card", amount: order.Total);
Console.WriteLine($"Payment Status: {(payment.IsSuccessful ? "Success" : "Failed")}");


EXAMPLE 2: Managing Customer Loyalty Program
==============================================

var customerService = new CustomerService();

// Create customer
var customer = customerService.CreateCustomer(
    name: "John Smith",
    phoneNumber: "555-0123",
    email: "john@example.com"
);

// Award loyalty points
customerService.AddLoyaltyPoints(customer.Id, 50);

// Redeem loyalty points
customerService.RedeemLoyaltyPoints(customer.Id, 25);


EXAMPLE 3: Daily Sales Report
==============================

var today = DateTime.UtcNow.Date;
var tomorrow = today.AddDays(1);

var totalRevenue = paymentService.GetTotalRevenue(today, tomorrow);
Console.WriteLine($"Today's Revenue: {CurrencyFormatter.Format(totalRevenue)}");

var revenueByMethod = paymentService.GetRevenueByPaymentMethod(today, tomorrow);
foreach (var method in revenueByMethod)
{
    Console.WriteLine($"{method.Key}: {CurrencyFormatter.Format(method.Value)}");
}


EXAMPLE 4: Table Management
============================

var tableService = new TableService(10);

// Check table status
var allTables = tableService.GetAllTables();
var availableTables = tableService.GetAvailableTables();
var occupiedTables = tableService.GetOccupiedTables();

// Occupy and release tables
var order = orderService.CreateOrder(tableNumber: 5);
tableService.OccupyTable(5, order);
tableService.ReleaseTable(5);


EXAMPLE 5: Menu Management
===========================

var menuService = new MenuService();

// Add new menu item
var newItem = new MenuItem
{
    Name = "Grilled Salmon",
    Description = "Fresh salmon with vegetables",
    Price = 14.99m,
    Category = "Main Course",
    IsAvailable = true,
    PrepTime = 12
};
menuService.AddMenuItem(newItem);

// Browse menu by category
var categories = menuService.GetCategories();
foreach (var category in categories)
{
    var items = menuService.GetItemsByCategory(category);
    Console.WriteLine($"{category}: {items.Count} items");
}


EXAMPLE 6: Logging and Error Handling
======================================

var logger = new Logger("pos_system.log");

try
{
    logger.LogInfo("POS System started");

    var testOrder = orderService.CreateOrder(tableNumber: 5);
    logger.LogInfo($"Order {testOrder.OrderNumber} created");
}
catch (Exception ex)
{
    logger.LogError("Error processing order", ex);
}


EXAMPLE 7: Data Validation
===========================

// Validate email
if (ValidationHelper.IsValidEmail("test@example.com"))
{
    Console.WriteLine("Valid email");
}

// Validate phone number
if (ValidationHelper.IsValidPhoneNumber("555-1234"))
{
    Console.WriteLine("Valid phone");
}

// Validate positive decimal
if (ValidationHelper.IsPositiveDecimal(19.99m))
{
    Console.WriteLine("Valid price");
}


EXAMPLE 8: Multiple Table Orders
=================================

var multiTableOrders = new Dictionary<int, Order>();

for (int tableNum = 1; tableNum <= 5; tableNum++)
{
    var tableOrder = orderService.CreateOrder(tableNumber: tableNum);
    tableService.OccupyTable(tableNum, tableOrder);
    multiTableOrders[tableNum] = tableOrder;
}

var activeOrders = orderService.GetActiveOrders();
Console.WriteLine($"Active Orders: {activeOrders.Count}");


EXAMPLE 9: Order with Special Instructions
===========================================

var specialOrder = orderService.CreateOrder(tableNumber: 7);
var menuItem = menuService.GetAllItems().FirstOrDefault();

if (menuItem != null)
{
    orderService.AddItemToOrder(
        specialOrder,
        menuItem,
        quantity: 1,
        specialInstructions: "No onions, extra tomato, dressing on side"
    );
}

foreach (var item in specialOrder.Items)
{
    Console.WriteLine($"{item.MenuItem.Name}");
    Console.WriteLine($"Instructions: {item.SpecialInstructions}");
}


EXAMPLE 10: Date Range Queries
===============================

var weekAgo = DateTime.UtcNow.AddDays(-7);
var now = DateTime.UtcNow;

// Orders from past week
var pastWeekOrders = orderService.GetOrdersByDateRange(weekAgo, now);
Console.WriteLine($"Orders (7 days): {pastWeekOrders.Count}");

// Revenue from past week
var weekRevenue = paymentService.GetTotalRevenue(weekAgo, now);
Console.WriteLine($"Revenue (7 days): {CurrencyFormatter.Format(weekRevenue)}");


FORMATTING UTILITIES
====================

// Currency formatting
Console.WriteLine(CurrencyFormatter.Format(25.50m));                    // $25.50
Console.WriteLine(CurrencyFormatter.FormatCurrency(25.50m, "EUR"));   // €25.50

// Date formatting
Console.WriteLine(DateTimeHelper.FormatDate(DateTime.UtcNow));         // yyyy-MM-dd
Console.WriteLine(DateTimeHelper.FormatTime(DateTime.UtcNow));         // HH:mm:ss
Console.WriteLine(DateTimeHelper.FormatDateTime(DateTime.UtcNow));     // yyyy-MM-dd HH:mm:ss

*/
