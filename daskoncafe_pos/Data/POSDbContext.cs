using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using daskoncafe_pos.Models;
using BCrypt.Net;

namespace daskoncafe_pos.Data;

public class POSDbContext : DbContext
{
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Table> Tables { get; set; }
    public DbSet<Setting> Settings { get; set; }
    public DbSet<ExtraItem> ExtraItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DasKonCafePOS");

        if (!Directory.Exists(dataFolder))
        {
            Directory.CreateDirectory(dataFolder);
        }

        var dbPath = Path.Combine(dataFolder, "pos_database.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.MenuItem)
            .WithMany()
            .HasForeignKey(oi => oi.MenuItemId);

        // Create default cashier users
        var defaultUser = new User
        {
            Id = 1,
            Username = "cashier",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"), // Default password
            FullName = "Default Cashier",
            Email = "cashier@restaurant.com",
            Role = "Cashier",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var defaultUser2 = new User
        {
            Id = 2,
            Username = "cash1",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("cash1"), // user requested
            FullName = "Cashier One",
            Email = "cash1@restaurant.com",
            Role = "Cashier",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        modelBuilder.Entity<User>().HasData(defaultUser, defaultUser2);

        // Create sample menu items
        var sampleMenuItems = new[]
        {
            new MenuItem { Id = 1, Name = "Espresso", Description = "Strong black coffee", Price = 2.50m, Category = "Coffee", IsAvailable = true, PrepTime = 2, CreatedAt = DateTime.UtcNow },
            new MenuItem { Id = 2, Name = "Latte", Description = "Coffee with steamed milk", Price = 3.50m, Category = "Coffee", IsAvailable = true, PrepTime = 3, CreatedAt = DateTime.UtcNow },
            new MenuItem { Id = 3, Name = "Croissant", Description = "Fresh buttery croissant", Price = 3.00m, Category = "Pastries", IsAvailable = true, PrepTime = 1, CreatedAt = DateTime.UtcNow },
            new MenuItem { Id = 4, Name = "Caesar Salad", Description = "Fresh salad with caesar dressing", Price = 8.50m, Category = "Salads", IsAvailable = true, PrepTime = 5, CreatedAt = DateTime.UtcNow },
            new MenuItem { Id = 5, Name = "Chicken Sandwich", Description = "Grilled chicken on whole wheat bread", Price = 9.99m, Category = "Sandwiches", IsAvailable = true, PrepTime = 7, CreatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<MenuItem>().HasData(sampleMenuItems);

        // Create sample inventory items
        var sampleInventory = new[]
        {
            new InventoryItem { Id = 1, ItemName = "Coffee Beans", SKU = "CB-001", WarehouseQuantity = 50, CounterQuantity = 10, ReorderLevel = 20, UnitPrice = 5.00m, Unit = "kg", Category = "Beverages", CreatedAt = DateTime.UtcNow },
            new InventoryItem { Id = 2, ItemName = "Milk", SKU = "MK-001", WarehouseQuantity = 100, CounterQuantity = 20, ReorderLevel = 30, UnitPrice = 2.00m, Unit = "liter", Category = "Dairy", CreatedAt = DateTime.UtcNow },
            new InventoryItem { Id = 3, ItemName = "Sugar", SKU = "SG-001", WarehouseQuantity = 30, CounterQuantity = 5, ReorderLevel = 15, UnitPrice = 3.00m, Unit = "kg", Category = "Condiments", CreatedAt = DateTime.UtcNow },
            new InventoryItem { Id = 4, ItemName = "Flour", SKU = "FL-001", WarehouseQuantity = 25, CounterQuantity = 8, ReorderLevel = 10, UnitPrice = 2.50m, Unit = "kg", Category = "Baking", CreatedAt = DateTime.UtcNow },
            new InventoryItem { Id = 5, ItemName = "Butter", SKU = "BT-001", WarehouseQuantity = 15, CounterQuantity = 3, ReorderLevel = 8, UnitPrice = 6.00m, Unit = "kg", Category = "Dairy", CreatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<InventoryItem>().HasData(sampleInventory);

        // Create sample tables
        var sampleTables = new List<Table>();
        for (int i = 1; i <= 10; i++)
        {
            sampleTables.Add(new Table
            {
                Id = i,
                TableNumber = i,
                Capacity = i <= 4 ? 2 : (i <= 7 ? 4 : 6),
                IsOccupied = false
            });
        }

        modelBuilder.Entity<Table>().HasData(sampleTables);

        // Default settings
        modelBuilder.Entity<Setting>().HasData(
            new Setting { Id = 1, Key = "RestaurantName", Value = "DasKon Café" },
            new Setting { Id = 2, Key = "Currency", Value = "LKR" },
            new Setting { Id = 3, Key = "TaxRate", Value = "8" }
        );

        // Sample extra items
        modelBuilder.Entity<ExtraItem>().HasData(
            new ExtraItem { Id = 1, Name = "Extra Cheese", Price = 1.50m, Description = "Add more cheese" },
            new ExtraItem { Id = 2, Name = "Extra Chicken", Price = 2.50m, Description = "Add more chicken" }
        );
    }
}
