using System.Windows;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;

namespace daskoncafe_pos.Views.Pages
{
    public partial class InventoryPage : Page
    {
        private InventoryLocation _location;
        private List<InventoryItemView> _allItems = new();

        public InventoryPage(InventoryLocation location)
        {
            InitializeComponent();
            _location = location;

            PageTitle.Text = location == InventoryLocation.Warehouse 
                ? "Warehouse Inventory" 
                : "Counter Stock";

            LoadInventory();
        }

        private void InventoryGrid_RowEditEnding(object sender, System.Windows.Controls.DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction == System.Windows.Controls.DataGridEditAction.Commit)
            {
                var view = e.Row.Item as InventoryItemView;
                if (view != null)
                {
                    try
                    {
                        using var context = new POSDbContext();
                        var item = context.InventoryItems.Find(view.Id);
                        if (item != null)
                        {
                            if (view.Location == InventoryLocation.Warehouse)
                                item.WarehouseQuantity = view.CurrentQuantity;
                            else
                                item.CounterQuantity = view.CurrentQuantity;

                            item.UnitPrice = view.UnitPrice;
                            item.ReorderLevel = view.ReorderLevel;
                            item.UpdatedAt = DateTime.UtcNow;
                            context.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving inventory change: {ex.Message}", "Error");
                    }
                }
            }
        }

        private void LoadInventory()
        {
            try
            {
                using (var context = new POSDbContext())
                {
                    var items = context.InventoryItems.Where(i => i.IsActive).ToList();

                    _allItems = items.Select(i => new InventoryItemView
                    {
                        Id = i.Id,
                        ItemName = i.ItemName,
                        SKU = i.SKU,
                        Category = i.Category,
                        CurrentQuantity = _location == InventoryLocation.Warehouse 
                            ? i.WarehouseQuantity 
                            : i.CounterQuantity,
                        Unit = i.Unit,
                        UnitPrice = i.UnitPrice,
                        ReorderLevel = i.ReorderLevel,
                        StockStatus = i.IsLowStock ? "⚠️ Low Stock" : "✓ OK",
                        Location = _location,
                        OriginalItem = i
                    }).ToList();

                    InventoryGrid.ItemsSource = _allItems;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory: {ex.Message}", "Error");
            }
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddInventoryWindow(_location);
            if (addWindow.ShowDialog() == true)
            {
                LoadInventory();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (InventoryGrid.SelectedItem is InventoryItemView item)
            {
                var editWindow = new EditInventoryWindow(item.OriginalItem, _location);
                if (editWindow.ShowDialog() == true)
                {
                    LoadInventory();
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (InventoryGrid.SelectedItem is InventoryItemView item)
            {
                if (MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", 
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new POSDbContext())
                        {
                            var inventoryItem = context.InventoryItems.Find(item.Id);
                            if (inventoryItem != null)
                            {
                                inventoryItem.IsActive = false;
                                context.SaveChanges();
                                LoadInventory();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting item: {ex.Message}", "Error");
                    }
                }
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadInventory();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchTerm = SearchBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                InventoryGrid.ItemsSource = _allItems;
            }
            else
            {
                var filtered = _allItems.Where(i => 
                    i.ItemName.ToLower().Contains(searchTerm) || 
                    i.SKU.ToLower().Contains(searchTerm) ||
                    i.Category.ToLower().Contains(searchTerm)).ToList();
                InventoryGrid.ItemsSource = filtered;
            }
        }
    }

    public class InventoryItemView
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int ReorderLevel { get; set; }
        public string StockStatus { get; set; } = string.Empty;
        public InventoryLocation Location { get; set; }
        public InventoryItem OriginalItem { get; set; } = null!;
    }
}
