using System;
using System.Windows;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;

namespace daskoncafe_pos.Views.Pages
{
    public partial class EditInventoryWindow : Window
    {
        private InventoryItem _item;
        private InventoryLocation _location;

        public EditInventoryWindow(InventoryItem item, InventoryLocation location)
        {
            InitializeComponent();
            _item = item;
            _location = location;
            LoadItemData();
        }

        private void LoadItemData()
        {
            ItemNameBox.Text = _item.ItemName;
            SKUBox.Text = _item.SKU;
            UnitPriceBox.Text = _item.UnitPrice.ToString();
            ReorderLevelBox.Text = _item.ReorderLevel.ToString();

            if (_location == InventoryLocation.Counter)
            {
                QuantityLabel.Text = "Counter Quantity";
                QuantityBox.Text = _item.CounterQuantity.ToString();
            }
            else
            {
                QuantityLabel.Text = "Warehouse Quantity";
                QuantityBox.Text = _item.WarehouseQuantity.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(UnitPriceBox.Text, out decimal price) ||
                !int.TryParse(QuantityBox.Text, out int quantity) ||
                !int.TryParse(ReorderLevelBox.Text, out int reorderLevel))
            {
                MessageBox.Show("Please enter valid numbers", "Validation");
                return;
            }

            try
            {
                using (var context = new POSDbContext())
                {
                    var item = context.InventoryItems.Find(_item.Id);
                    if (item != null)
                    {
                        item.ItemName = ItemNameBox.Text;
                        item.SKU = SKUBox.Text;
                        item.UnitPrice = price;
                        item.ReorderLevel = reorderLevel;
                        item.UpdatedAt = DateTime.UtcNow;

                        if (_location == InventoryLocation.Warehouse)
                            item.WarehouseQuantity = quantity;
                        else
                            item.CounterQuantity = quantity;

                        context.SaveChanges();
                        MessageBox.Show("Item updated successfully", "Success");
                        this.DialogResult = true;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating item: {ex.Message}", "Error");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
