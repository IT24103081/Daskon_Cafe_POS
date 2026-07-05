using System.Windows;
using Microsoft.Win32;
using System.IO;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;
using System.Linq;

namespace daskoncafe_pos.Views.Pages
{
    public partial class ManageMenuWindow : Window
    {
        private string _imagePath = string.Empty;

        public ManageMenuWindow()
        {
            try
            {
                InitializeComponent();
                LoadMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing Manage Menu window: {ex.Message}\n{ex.StackTrace}", "Error");
            }
        }

        private void AddTargetCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var combo = this.FindName("AddTargetCombo") as System.Windows.Controls.ComboBox;
            var addExtraBtn = this.FindName("AddExtraButton") as System.Windows.Controls.Button;
            var primaryBtn = this.FindName("PrimaryAddButton") as System.Windows.Controls.Button;
            if (combo == null || addExtraBtn == null || primaryBtn == null) return;

            if (combo.SelectedIndex == 0) // Menu Item
            {
                addExtraBtn.Visibility = System.Windows.Visibility.Collapsed;
                primaryBtn.Visibility = System.Windows.Visibility.Visible;
            }
            else // Extra Item
            {
                addExtraBtn.Visibility = System.Windows.Visibility.Visible;
                primaryBtn.Visibility = System.Windows.Visibility.Collapsed;
            }
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (dlg.ShowDialog() == true)
            {
                _imagePath = dlg.FileName;
                PreviewImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(_imagePath));
            }
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var combo = this.FindName("AddTargetCombo") as System.Windows.Controls.ComboBox;
            if (combo != null && combo.SelectedIndex == 1)
            {
                // Extra add - delegate to AddExtra_Click
                AddExtra_Click(sender, e);
                return;
            }

            if (string.IsNullOrWhiteSpace(NameBox.Text) || !decimal.TryParse(PriceBox.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid name and price", "Validation");
                return;
            }

            using var context = new POSDbContext();
            var menuItem = new MenuItem
            {
                Name = NameBox.Text,
                Category = CategoryBox.Text,
                Price = price,
                PrepTime = int.TryParse(PrepTimeBox.Text, out int pt) ? pt : 0,
                ImagePath = _imagePath ?? string.Empty,
                IsAvailable = true,
                CreatedAt = System.DateTime.UtcNow
            };

            context.MenuItems.Add(menuItem);
            context.SaveChanges();

            LoadMenu();
            NameBox.Clear();
            CategoryBox.Clear();
            PriceBox.Clear();
            PrepTimeBox.Clear();
            PreviewImage.Source = null;
            _imagePath = string.Empty;
        }

        private void LoadMenu()
        {
            using var context = new POSDbContext();
            var items = context.MenuItems.OrderBy(m => m.Name).ToList();
            MenuGrid.ItemsSource = items;
            LoadExtras();
        }

        private void AddExtra_Click(object sender, RoutedEventArgs e)
        {
            var nameBox = this.FindName("ExtraNameBox") as System.Windows.Controls.TextBox;
            var priceBox = this.FindName("ExtraPriceBox") as System.Windows.Controls.TextBox;
            if (nameBox == null || priceBox == null)
            {
                MessageBox.Show("UI not ready", "Error");
                return;
            }

            if (string.IsNullOrWhiteSpace(nameBox.Text) || !decimal.TryParse(priceBox.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid extra name and price", "Validation");
                return;
            }

            using var context = new POSDbContext();
            var extra = new ExtraItem { Name = nameBox.Text, Price = price, Description = "" };
            context.ExtraItems.Add(extra);
            context.SaveChanges();

            nameBox.Clear();
            priceBox.Clear();
            LoadExtras();
        }

        private void RemoveExtra_Click(object sender, RoutedEventArgs e)
        {
            var extrasGrid = this.FindName("ExtrasGrid") as System.Windows.Controls.DataGrid;
            if (extrasGrid == null) return;

            if (extrasGrid.SelectedItem is ExtraItem ex)
            {
                if (MessageBox.Show($"Remove extra {ex.Name}?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using var context = new POSDbContext();
                    var item = context.ExtraItems.Find(ex.Id);
                    if (item != null)
                    {
                        context.ExtraItems.Remove(item);
                        context.SaveChanges();
                        LoadExtras();
                    }
                }
            }
        }

        // Added: Manage extra items
        private void LoadExtras()
        {
            using var context = new POSDbContext();
            var extras = context.ExtraItems.OrderBy(e => e.Name).ToList();
            var extrasGrid = this.FindName("ExtrasGrid") as System.Windows.Controls.DataGrid;
            if (extrasGrid != null)
                extrasGrid.ItemsSource = extras;
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (MenuGrid.SelectedItem is MenuItem mi)
            {
                if (MessageBox.Show($"Remove {mi.Name}?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using var context = new POSDbContext();
                    var item = context.MenuItems.Find(mi.Id);
                    if (item != null)
                    {
                        context.MenuItems.Remove(item);
                        context.SaveChanges();
                        LoadMenu();
                    }
                }
            }
        }
    }
}
