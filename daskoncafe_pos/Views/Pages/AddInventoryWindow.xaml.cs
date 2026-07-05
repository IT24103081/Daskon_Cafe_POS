using System;
using System.Windows;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;

namespace daskoncafe_pos.Views.Pages
{
    public partial class AddInventoryWindow : Window
    {
        private InventoryLocation _location;

        public AddInventoryWindow(InventoryLocation location)
        {
            InitializeComponent();
            _location = location;

            if (location == InventoryLocation.Counter)
            {
                QuantityLabel.Text = "Counter Quantity *";
            }
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ItemNameBox.Text) || string.IsNullOrWhiteSpace(SKUBox.Text))
            {
                MessageBox.Show("Please fill in all required fields", "Validation");
                return;
            }

            if (!decimal.TryParse(UnitPriceBox.Text, out decimal price) || 
                !int.TryParse(QuantityBox.Text, out int quantity) ||
                !int.TryParse(ReorderLevelBox.Text, out int reorderLevel))
            {
                MessageBox.Show("Please enter valid numbers for price, quantity, and reorder level", "Validation");
                return;
            }

            try
            {
                using (var context = new POSDbContext())
                {
                    var item = new InventoryItem
                    {
                        ItemName = ItemNameBox.Text,
                        SKU = SKUBox.Text,
                        Category = CategoryBox.Text,
                        UnitPrice = price,
                        Unit = UnitBox.Text,
                        ReorderLevel = reorderLevel,
                        WarehouseQuantity = _location == InventoryLocation.Warehouse ? quantity : 0,
                        CounterQuantity = _location == InventoryLocation.Counter ? quantity : 0,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.InventoryItems.Add(item);
                    context.SaveChanges();

                    MessageBox.Show("Item added successfully", "Success");
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding item: {ex.Message}", "Error");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
