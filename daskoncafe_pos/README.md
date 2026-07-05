# Restaurant POS System

A comprehensive Point of Sale (POS) system designed for restaurants and cafes.

## Project Structure

```
daskoncafe_pos/
├── Models/
│   ├── MenuItem.cs          # Menu item model with pricing and preparation time
│   ├── Order.cs             # Order model with status tracking
│   ├── OrderItem.cs         # Individual items within an order
│   ├── Customer.cs          # Customer information and loyalty points
│   ├── Table.cs             # Restaurant table management
│   ├── Payment.cs           # Payment transaction details
│   └── User.cs              # Staff user accounts and roles
│
├── Services/
│   ├── MenuService.cs       # Menu management and retrieval
│   ├── OrderService.cs      # Order creation, updates, and calculations
│   ├── PaymentService.cs    # Payment processing and revenue reports
│   ├── TableService.cs      # Table availability and occupancy
│   └── CustomerService.cs   # Customer management and loyalty points
│
├── UI/
│   └── POSInterface.cs      # Console-based user interface
│
├── Utilities/
│   ├── Helpers.cs           # Formatting and validation helpers
│   └── Logger.cs            # Logging functionality
│
├── Program.cs               # Application entry point
└── daskoncafe_pos.csproj    # Project file
```

## Features

### Menu Management
- Add, update, and delete menu items
- Organize items by category
- Track preparation time and availability
- Price management

### Order Management
- Create orders for dine-in or takeout
- Add multiple items to an order with special instructions
- Update item quantities
- Calculate subtotals, taxes, and discounts
- Order status tracking (Pending, Confirmed, Preparing, Ready, Served, Completed)

### Payment Processing
- Multiple payment methods (Cash, Card, Digital)
- Automatic receipt generation
- Revenue tracking by date and payment method
- Transaction IDs and successful payment validation

### Table Management
- Track table occupancy
- Assign orders to tables
- View available and occupied tables
- Capacity management

### Customer Management
- Customer profiles with contact information
- Loyalty points system
- Order history tracking
- Customer lookup by phone number

### Reporting
- Daily revenue reports
- Payment method breakdown
- Order completion metrics
- Customer analytics

## Model Descriptions

### MenuItem
Properties: Id, Name, Description, Price, Category, IsAvailable, ImagePath, PrepTime

### Order
Properties: Id, OrderNumber, TableNumber, CreatedAt, CompletedAt, Status, Items, SubTotal, Tax, Discount, Total, PaymentMethod, IsPaid, Notes

### OrderItem
Properties: Id, OrderId, MenuItemId, MenuItem, Quantity, UnitPrice, Subtotal, SpecialInstructions

### Customer
Properties: Id, Name, PhoneNumber, Email, Address, RegisteredAt, LoyaltyPoints

### Table
Properties: Id, TableNumber, Capacity, IsOccupied, CurrentOrderId, CurrentOrder

### Payment
Properties: Id, OrderId, Order, Amount, PaymentMethod, PaymentDate, TransactionId, IsSuccessful

### User
Properties: Id, Username, PasswordHash, FullName, Email, Role, IsActive, CreatedAt

## Service Methods

### MenuService
- `GetAllItems()` - Retrieve all menu items
- `GetItemById(id)` - Get specific menu item
- `GetItemsByCategory(category)` - Filter items by category
- `GetCategories()` - List all categories
- `AddMenuItem(item)` - Add new menu item
- `UpdateMenuItem(id, item)` - Update existing item
- `DeleteMenuItem(id)` - Remove menu item

### OrderService
- `CreateOrder(tableNumber)` - Create new order
- `GetOrderById(id)` - Retrieve order
- `GetActiveOrders()` - Get non-completed orders
- `GetCompletedOrders()` - Get finished orders
- `AddItemToOrder(order, item, quantity, instructions)` - Add items
- `RemoveItemFromOrder(order, itemId)` - Remove items
- `UpdateOrderItemQuantity(order, itemId, quantity)` - Change quantity
- `CalculateOrderTotal(order, taxRate, discount)` - Calculate totals
- `UpdateOrderStatus(order, status)` - Change order status
- `CompleteOrder(orderId)` - Mark order as complete

### PaymentService
- `ProcessPayment(order, method, amount)` - Process transaction
- `GetPaymentsByDate(date)` - Retrieve daily payments
- `GetTotalRevenue(startDate, endDate)` - Revenue summary
- `GetRevenueByPaymentMethod(startDate, endDate)` - Payment breakdown

### TableService
- `GetAllTables()` - List all tables
- `GetTableById(id)` / `GetTableByNumber(number)` - Retrieve table
- `GetAvailableTables()` - Find empty tables
- `GetOccupiedTables()` - Find occupied tables
- `OccupyTable(number, order)` - Assign order to table
- `ReleaseTable(number)` - Free up table
- `GetAvailableTableCount()` - Count empty tables

### CustomerService
- `CreateCustomer(name, phone, email)` - Add new customer
- `GetCustomerById(id)` / `GetCustomerByPhone(phone)` - Retrieve customer
- `GetAllCustomers()` - List all customers
- `UpdateCustomer(id, customer)` - Modify customer info
- `AddLoyaltyPoints(customerId, points)` - Award points
- `RedeemLoyaltyPoints(customerId, points)` - Use points

## Usage Example

```csharp
// Create services
var menuService = new MenuService();
var orderService = new OrderService();
var paymentService = new PaymentService();
var tableService = new TableService(10);

// Create and process an order
var order = orderService.CreateOrder(tableNumber: 1);
var menuItem = menuService.GetItemById(1);
orderService.AddItemToOrder(order, menuItem, quantity: 2);

// Calculate totals
orderService.CalculateOrderTotal(order, taxRate: 0.08m, discount: 0);

// Process payment
var payment = paymentService.ProcessPayment(order, "Card", order.Total);

// Complete order
orderService.UpdateOrderStatus(order, OrderStatus.Completed);
```

## Running the Application

```bash
dotnet run
```

The application will launch an interactive console-based POS interface with the following options:
1. Manage Orders - Create orders, add items, process payments
2. View Menu - Browse all menu items by category
3. Manage Tables - Check table status and occupancy
4. View Reports - See revenue and sales metrics
5. Manage Customers - Add and view customer profiles

## Future Enhancements

- Database integration (SQL Server, PostgreSQL)
- Graphical user interface (WPF, WinForms, or web-based)
- Kitchen display system
- Inventory management
- Employee management and permissions
- Receipt printing
- Integration with payment gateways
- Multi-location support
- Analytics dashboard
- Mobile ordering app

## Tech Stack

- **.NET 10** - Framework
- **C# 13** - Programming Language
- **Console Application** - UI (can be upgraded to GUI)

## Notes

- Sample menu data is automatically initialized
- 10 tables are automatically created with varying capacities
- All data is currently stored in memory (add database integration as needed)
- Logging is available for tracking application events
