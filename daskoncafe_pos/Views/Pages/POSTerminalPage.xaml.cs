using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;

namespace daskoncafe_pos.Views.Pages
{
    public partial class POSTerminalPage : Page
    {
        private User _currentUser;
        private Order _currentOrder;
        private List<OrderItem> _orderItems = new();

        public POSTerminalPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _currentOrder = new Order();
            PaymentMethodCombo.SelectedIndex = 0;
            LoadMenuItems();
        }

        private void ManageMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new ManageMenuWindow();
                win.Owner = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                win.ShowDialog();
                LoadMenuItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Manage Menu: {ex.Message}\n{ex.StackTrace}", "Error");
            }
        }

        private void LoadMenuItems()
        {
            try
            {
                using (var context = new POSDbContext())
                {
                    var categories = context.MenuItems
                        .Where(m => m.IsAvailable)
                        .Select(m => m.Category)
                        .Distinct()
                        .OrderBy(c => c)
                        .ToList();

                    CategoryCombo.ItemsSource = categories;
                    DisplayMenuItems(null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading menu: {ex.Message}", "Error");
            }
        }

        private void DisplayMenuItems(string? category)
        {
            try
            {
                ItemsGrid.Children.Clear();
                ItemsGrid.RowDefinitions.Clear();

                using (var context = new POSDbContext())
                {
                    var items = context.MenuItems.Where(m => m.IsAvailable);

                    if (!string.IsNullOrEmpty(category))
                        items = items.Where(m => m.Category == category);

                    var menuItems = items.ToList();
                    int rowIndex = 0;

                    foreach (var item in menuItems)
                    {
                        int col = menuItems.IndexOf(item) % 2;
                        int row = (menuItems.IndexOf(item)) / 2;

                        if (col == 0 && ItemsGrid.RowDefinitions.Count <= row)
                        {
                            ItemsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(160) });
                        }

                        var button = CreateMenuButton(item);
                        // Attach right-click to show extras selection
                        button.MouseRightButtonUp += (s, e) => ShowExtrasDialog(item);
                        Grid.SetColumn(button, col);
                        Grid.SetRow(button, row);
                        ItemsGrid.Children.Add(button);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying items: {ex.Message}", "Error");
            }
        }

        private Border CreateMenuButton(Models.MenuItem item)
        {
            var border = new Border
            {
                Background = System.Windows.Media.Brushes.White,
                CornerRadius = new CornerRadius(8),
                BorderBrush = System.Windows.Media.Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(5),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = $"Price: {daskoncafe_pos.Utilities.CurrencyFormatter.Format(item.Price ?? 0m)}\nPrep time: {item.PrepTime ?? 0} min"
            };

            // Create content stack with image (if available), name and price
            var contentStack = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = Double.NaN
            };

            // Image area
            if (!string.IsNullOrWhiteSpace(item.ImagePath))
            {
                try
                {
                    var bmp = new System.Windows.Media.Imaging.BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(item.ImagePath, UriKind.RelativeOrAbsolute);
                    bmp.DecodePixelHeight = 80;
                    bmp.EndInit();

                    var img = new System.Windows.Controls.Image
                    {
                        Source = bmp,
                        Height = 80,
                        Stretch = System.Windows.Media.Stretch.Uniform,
                        Margin = new Thickness(0, 6, 0, 6),
                        HorizontalAlignment = HorizontalAlignment.Center
                    };
                    contentStack.Children.Add(img);
                }
                catch
                {
                    // ignore image load errors
                }
            }
            else
            {
                // placeholder spacing when no image
                contentStack.Children.Add(new System.Windows.Controls.Border { Height = 12, Background = System.Windows.Media.Brushes.Transparent });
            }

            // Name, price and prep time (use safe defaults if values null)
            contentStack.Children.Add(new TextBlock { Text = item.Name ?? string.Empty, FontWeight = FontWeights.Bold, FontSize = 14, TextAlignment = TextAlignment.Center, Margin = new Thickness(0,4,0,2) });
            var priceVal = item.Price ?? 0m;
            contentStack.Children.Add(new TextBlock { Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(priceVal), FontSize = 12, Foreground = System.Windows.Media.Brushes.Green, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 4) });
            var prep = item.PrepTime ?? 0;
            contentStack.Children.Add(new TextBlock { Text = $"Prep: {prep} min", FontSize = 11, Foreground = System.Windows.Media.Brushes.Gray, TextAlignment = TextAlignment.Center });

            var button = new Button
            {
                Content = contentStack,
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(10),
                VerticalContentAlignment = VerticalAlignment.Top,
                HorizontalContentAlignment = HorizontalAlignment.Stretch
            };

            button.Click += (s, e) => AddItemToOrder(item);
            border.Child = button;
            return border;
        }

        private void AddItemToOrder(Models.MenuItem item)
        {
            var existingItem = _orderItems.FirstOrDefault(oi => oi.MenuItemId == item.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                _orderItems.Add(new OrderItem
                {
                    MenuItemId = item.Id,
                    MenuItem = item,
                    Quantity = 1,
                    UnitPrice = item.Price ?? 0m
                });
            }

            UpdateOrderSummary();
        }

        // Show a simple dialog to select extras for a menu item
        private void ShowExtrasDialog(Models.MenuItem item)
        {
            try
            {
                using var context = new POSDbContext();
                var extras = context.ExtraItems.OrderBy(e => e.Name).ToList();

                var win = new Window
                {
                    Title = $"Select Extras for {item.Name}",
                    Width = 400,
                    Height = 400,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault(),
                    Content = new System.Windows.Controls.StackPanel()
                };

                var panel = win.Content as System.Windows.Controls.StackPanel;
                var list = new System.Windows.Controls.ListBox { SelectionMode = System.Windows.Controls.SelectionMode.Multiple };
                foreach (var ex in extras)
                {
                    list.Items.Add(new System.Windows.Controls.CheckBox { Content = $"{ex.Name} - {daskoncafe_pos.Utilities.CurrencyFormatter.Format(ex.Price)}", Tag = ex });
                }
                panel.Children.Add(list);

                var addBtn = new System.Windows.Controls.Button { Content = "Add to Order", Height = 40, Margin = new Thickness(0,10,0,0), Background = System.Windows.Media.Brushes.Green, Foreground = System.Windows.Media.Brushes.White };
                addBtn.Click += (s, e) =>
                {
                    var selected = new List<ExtraItem>();
                    foreach (var child in list.Items)
                    {
                        if (child is System.Windows.Controls.CheckBox cb && cb.IsChecked == true && cb.Tag is ExtraItem ex)
                            selected.Add(ex);
                    }

                    // Add item and extras to order
                    var orderItem = _orderItems.FirstOrDefault(oi => oi.MenuItemId == item.Id);
                    if (orderItem == null)
                    {
                    orderItem = new OrderItem { MenuItemId = item.Id, MenuItem = item, Quantity = 1, UnitPrice = item.Price ?? 0m };
                        _orderItems.Add(orderItem);
                    }

                    // Attach extras
                    var existingExtras = orderItem.Extras;
                    foreach (var ex in selected)
                    {
                        if (!existingExtras.Contains(ex.Id))
                            existingExtras.Add(ex.Id);
                    }
                    orderItem.Extras = existingExtras;

                    UpdateOrderSummary();
                    win.Close();
                };

                panel.Children.Add(addBtn);

                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading extras: {ex.Message}", "Error");
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (OrderItemsGrid.SelectedItem is OrderItem item)
            {
                _orderItems.Remove(item);
                UpdateOrderSummary();
            }
        }

        private void UpdateOrderSummary()
        {
            OrderItemsGrid.ItemsSource = null;
            OrderItemsGrid.ItemsSource = _orderItems;
            decimal subtotal = _orderItems.Sum(oi => oi.Subtotal + GetExtrasTotal(oi));
            decimal tax = subtotal * 0.08m;
            decimal total = subtotal + tax;

            SubtotalText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(subtotal);
            TaxText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(tax);
            TotalText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(total);
        }

        private decimal GetExtrasTotal(OrderItem oi)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(oi.ExtraItemIds)) return 0m;
                using var context = new POSDbContext();
                var ids = oi.Extras;
                var extras = context.ExtraItems.Where(e => ids.Contains(e.Id)).ToList();
                return extras.Sum(e => e.Price) * oi.Quantity;
            }
            catch
            {
                return 0m;
            }
        }

        private void CategoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CategoryCombo.SelectedItem is string category)
            {
                DisplayMenuItems(category);
            }
        }

        private void AllCategories_Click(object sender, RoutedEventArgs e)
        {
            CategoryCombo.SelectedIndex = -1;
            DisplayMenuItems(null);
        }

        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            // Redirect to billing page with current items for finalization (service charge, print, save)
            if (_orderItems.Count == 0)
            {
                MessageBox.Show("Please add items to the order", "Empty Order");
                return;
            }

            try
            {
                // Create copies of order items to pass to billing page
                var itemsToTransfer = _orderItems.Select(i => new OrderItem
                {
                    MenuItemId = i.MenuItemId,
                    MenuItem = i.MenuItem,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    SpecialInstructions = i.SpecialInstructions
                }).ToList();

                var main = System.Windows.Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                if (main != null)
                {
                    main.ContentFrame.Content = new BillsPage(itemsToTransfer);
                }

                // Clear current terminal order
                _orderItems.Clear();
                UpdateOrderSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error redirecting to billing: {ex.Message}", "Error");
            }
        }

        private void ClearOrder_Click(object sender, RoutedEventArgs e)
        {
            _orderItems.Clear();
            UpdateOrderSummary();
        }
    }
}
