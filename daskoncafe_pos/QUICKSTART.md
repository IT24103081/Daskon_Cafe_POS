# 🚀 Quick Start Guide

## Installation & Running

### Prerequisites
- .NET 10 SDK installed
- Visual Studio Community 2026 (or any .NET IDE)

### Start the Application
```powershell
cd daskoncafe_pos
dotnet run
```

---

## Main Menu Overview

When you run the application, you'll see this menu:

```
╔════════════════════════════════════════════════════╗
║        Restaurant POS System - Main Menu           ║
╠════════════════════════════════════════════════════╣
║ 1. Manage Orders                                   ║
║ 2. View Menu                                       ║
║ 3. Manage Tables                                   ║
║ 4. View Reports                                    ║
║ 5. Manage Customers                                ║
║ 6. Exit                                            ║
╚════════════════════════════════════════════════════╝
```

---

## Feature Quick Links

### 1️⃣ Manage Orders
- Create new orders for specific tables
- Add menu items to orders
- Modify quantities and special instructions
- Process payments
- Complete orders and generate receipts

### 2️⃣ View Menu
- Browse all menu items
- Organized by category (Coffee, Pastries, Salads, etc.)
- See prices and preparation times
- Pre-loaded with 5 sample items

### 3️⃣ Manage Tables
- See total number of tables (10 by default)
- Check occupancy status
- View available vs. occupied tables
- Assign orders to tables

### 4️⃣ View Reports
- Daily revenue summary
- Payment method breakdown (Cash, Card, Digital)
- Order completion metrics
- Average order values

### 5️⃣ Manage Customers
- Add new customers
- Track loyalty points
- View customer contact information
- Create customer profiles for frequent visitors

---

## Core Classes & How to Use Them

### Working with Menu
```csharp
var menuService = new MenuService();

// Get all items
var allItems = menuService.GetAllItems();

// Get by category
var coffees = menuService.GetItemsByCategory("Coffee");

// Get specific item
var espresso = menuService.GetItemById(1);

// Add new item
var newItem = new MenuItem 
{ 
	Name = "Americano", 
	Price = 3.00m, 
	Category = "Coffee",
	PrepTime = 2 
};
menuService.AddMenuItem(newItem);
```

### Creating an Order
```csharp
var orderService = new OrderService();
var menuService = new MenuService();

// Create order for table 5
var order = orderService.CreateOrder(tableNumber: 5);

// Get menu item
var latte = menuService.GetItemById(2);

// Add to order with special instructions
orderService.AddItemToOrder(
	order, 
	latte, 
	quantity: 2, 
	specialInstructions: "Extra hot, no foam"
);

// Calculate total with 8% tax
orderService.CalculateOrderTotal(order, taxRate: 0.08m);
```

### Processing Payment
```csharp
var paymentService = new PaymentService();

// Process credit card payment
var payment = paymentService.ProcessPayment(
	order: order,
	paymentMethod: "Card",
	amount: order.Total
);

if (payment.IsSuccessful)
{
	Console.WriteLine($"Payment successful! Transaction: {payment.TransactionId}");
}
```

### Managing Tables
```csharp
var tableService = new TableService(10); // 10 tables

// Get available tables
var available = tableService.GetAvailableTables();
Console.WriteLine($"Available tables: {available.Count}");

// Occupy table
tableService.OccupyTable(tableNumber: 3, order: order);

// Release table after order
tableService.ReleaseTable(tableNumber: 3);
```

### Customer Loyalty
```csharp
var customerService = new CustomerService();

// Create customer
var customer = customerService.CreateCustomer(
	name: "John Doe",
	phoneNumber: "555-0123",
	email: "john@example.com"
);

// Award loyalty points (1 point per dollar)
var points = (int)order.Total;
customerService.AddLoyaltyPoints(customer.Id, points);

// Redeem points
if (customerService.RedeemLoyaltyPoints(customer.Id, 50))
{
	Console.WriteLine("50 points redeemed!");
}
```

---

## Common Workflows

### Scenario 1: Customer Arrives (Dine-In)

1. **Create Order** → Select "Manage Orders" → "Create New Order" → Enter table number
2. **Add Items** → Browse menu by category → Add items with quantities
3. **View Order** → See all items, quantities, special instructions
4. **Modify** → Change quantities or remove items as needed
5. **Checkout** → Calculate total → Process payment
6. **Complete** → Mark as complete → Free up table

### Scenario 2: Check Daily Sales

1. Go to **View Reports**
2. See today's total revenue
3. View breakdown by payment method
4. Check number of orders completed
5. Review average order value

### Scenario 3: Manage Frequent Customer

1. Go to **Manage Customers**
2. Search customer by phone number or add new
3. View loyalty points balance
4. Add points from today's purchase
5. Customer can redeem points next visit

---

## File Structure Details

```
Models/             → Data structures (Customer, Order, MenuItem, etc.)
Services/           → Business logic (OrderService, MenuService, etc.)
UI/                 → User interface (Console menu)
Utilities/          → Helpers (Formatters, Validators, Logger)
Program.cs          → Application entry point
README.md           → Full documentation
ARCHITECTURE.txt    → System design diagrams
EXAMPLES.cs         → 10 code examples
PROJECT_SUMMARY.md  → Quick reference
QUICKSTART.md       → This file
```

---

## Formatting & Utilities

### Currency Formatting
```csharp
using daskoncafe_pos.Utilities;

decimal price = 19.99m;
Console.WriteLine(CurrencyFormatter.Format(price));           // $19.99
Console.WriteLine(CurrencyFormatter.FormatCurrency(price, "EUR")); // €19.99
```

### Date Formatting
```csharp
var now = DateTime.UtcNow;
Console.WriteLine(DateTimeHelper.FormatDate(now));     // 2024-12-25
Console.WriteLine(DateTimeHelper.FormatTime(now));     // 14:30:45
Console.WriteLine(DateTimeHelper.FormatDateTime(now)); // 2024-12-25 14:30:45
```

### Validation
```csharp
if (ValidationHelper.IsValidEmail("test@example.com"))
	Console.WriteLine("Valid email");

if (ValidationHelper.IsValidPhoneNumber("555-1234"))
	Console.WriteLine("Valid phone");

if (ValidationHelper.IsPositiveDecimal(25.99m))
	Console.WriteLine("Valid price");
```

---

## Logging

The system automatically logs events:

```csharp
var logger = new Logger("pos_system.log");

logger.LogInfo("Order created");
logger.LogWarning("Low inventory");
logger.LogError("Payment failed");
logger.LogError("Database connection error", exception);
```

Logs are saved to `Logs/` folder with timestamp and severity level.

---

## Sample Data Included

**Menu Items (Pre-loaded):**
- Espresso ($2.50)
- Latte ($3.50)
- Croissant ($3.00)
- Caesar Salad ($8.50)
- Chicken Sandwich ($9.99)

**Tables (Auto-created):**
- 10 tables total
- Tables 1-4: Capacity 2 persons each
- Tables 5-7: Capacity 4 persons each
- Tables 8-10: Capacity 6 persons each

---

## Customization Tips

### Add Menu Category
```csharp
// Modify MenuService.InitializeSampleMenu() to add new items
AddMenuItem(new MenuItem
{
	Name = "Grilled Chicken",
	Description = "Fresh grilled chicken breast",
	Price = 12.99m,
	Category = "Main Course",  // New category
	PrepTime = 10
});
```

### Change Number of Tables
```csharp
// In Program.cs or wherever TableService is instantiated
var tableService = new TableService(numberOfTables: 20); // Instead of 10
```

### Modify Tax Rate
```csharp
// When calculating order total
orderService.CalculateOrderTotal(order, taxRate: 0.10m); // 10% instead of 8%
```

### Add Payment Methods
The PaymentService supports any string for payment method:
- "Cash"
- "Card"
- "Digital"
- "Check" (add your own)
- "PayPal" (add your own)

---

## Troubleshooting

### Build fails
```bash
dotnet clean
dotnet restore
dotnet build
```

### Application won't start
- Ensure .NET 10 SDK is installed: `dotnet --version`
- Check Program.cs is in the root directory
- Verify all using statements are correct

### No menu items showing
- Check MenuService.InitializeSampleMenu() is being called
- Sample items are loaded automatically on service creation

### Table operations failing
- Ensure table numbers exist (1-10 by default)
- Check if table is already occupied before occupying
- Release table after completing order

---

## Next Steps

1. **Run the application** and explore the menu
2. **Create a test order** to understand the workflow
3. **Check the Reports** to see how sales are tracked
4. **Review EXAMPLES.cs** for more code samples
5. **Read README.md** for complete API reference

---

## Performance Notes

- All data is stored in **memory** (fast for development)
- For production, integrate a **database** (SQL Server, PostgreSQL)
- Currently supports ~1000+ orders in memory without performance issues
- Designed to scale to full database backend

---

## Support Files

- 📖 **README.md** - Complete feature documentation
- 🏗️ **ARCHITECTURE.txt** - System design and data flow
- 💻 **EXAMPLES.cs** - 10 practical code examples
- 📋 **PROJECT_SUMMARY.md** - Quick reference guide
- 🚀 **QUICKSTART.md** - This file

---

**Happy POSing! 🍽️** 

The POS system is ready to use. Start with the main menu and explore each feature.
