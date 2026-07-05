using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;

namespace daskoncafe_pos.Views.Pages
{
    public partial class BillsPage : Page
    {
        private List<OrderItem> _currentItems = new();

        public BillsPage()
        {
            InitializeComponent();
            FromDatePicker.SelectedDate = DateTime.UtcNow.AddDays(-30);
            ToDatePicker.SelectedDate = DateTime.UtcNow;
            LoadMenuItems();
            LoadBills();
            UpdateTotals();
        }

        // Constructor used when redirecting from POS terminal with selected items
        public BillsPage(List<OrderItem> initialItems)
        {
            InitializeComponent();
            FromDatePicker.SelectedDate = DateTime.UtcNow.AddDays(-30);
            ToDatePicker.SelectedDate = DateTime.UtcNow;

            // Copy items to local list (detach from any context)
            _currentItems = initialItems.Select(i => new OrderItem
            {
                MenuItemId = i.MenuItemId,
                MenuItem = i.MenuItem,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SpecialInstructions = i.SpecialInstructions,
                ExtraItemIds = i.ExtraItemIds
            }).ToList();

            LoadMenuItems();
            LoadBills();
            RefreshCurrentBillGrid();
            UpdateTotals();
        }

        private void LoadMenuItems()
        {
            try
            {
                using var context = new POSDbContext();
                var items = context.MenuItems.Where(m => m.IsAvailable).OrderBy(m => m.Name).ToList();

                MenuItemsPanel.Children.Clear();
                foreach (var mi in items)
                {
                    var btn = new Button
                    {
                        Content = $"{mi.Name} - {daskoncafe_pos.Utilities.CurrencyFormatter.Format(mi.Price ?? 0m)}",
                        Tag = mi,
                        Width = 200,
                        Height = 50,
                        Margin = new Thickness(5),
                        Cursor = System.Windows.Input.Cursors.Hand
                    };
                    btn.Click += MenuItem_Click;
                    MenuItemsPanel.Children.Add(btn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading menu items: {ex.Message}", "Error");
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is Models.MenuItem mi)
            {
                var existing = _currentItems.FirstOrDefault(i => i.MenuItemId == mi.Id);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    _currentItems.Add(new OrderItem { MenuItemId = mi.Id, MenuItem = mi, Quantity = 1, UnitPrice = mi.Price ?? 0m });
                }
                RefreshCurrentBillGrid();
            }
        }

        private void RefreshCurrentBillGrid()
        {
            CurrentBillGrid.ItemsSource = null;
            CurrentBillGrid.ItemsSource = _currentItems;
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subtotal = _currentItems.Sum(i => i.Subtotal);
            decimal service = 0m;
            if (decimal.TryParse(ServiceChargeBox.Text, out decimal svc))
                service = svc;

            // include extras
            try
            {
                using var context = new POSDbContext();
                decimal extrasTotal = 0m;
                foreach (var it in _currentItems)
                {
                    if (!string.IsNullOrWhiteSpace(it.ExtraItemIds))
                    {
                        var ids = it.Extras;
                        var exs = context.ExtraItems.Where(e => ids.Contains(e.Id)).ToList();
                        extrasTotal += exs.Sum(e => e.Price) * it.Quantity;
                    }
                }

                subtotal += extrasTotal;
            }
            catch { }

            decimal tax = (subtotal + service) * 0.08m;
            decimal total = subtotal + service + tax;

            SubtotalText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(subtotal);
            TaxText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(tax);
            TotalText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(total);
        }

        private void LoadBills()
        {
            try
            {
                using var context = new POSDbContext();
                var bills = context.Orders.OrderByDescending(o => o.CreatedAt).ToList();
                BillsGrid.ItemsSource = bills;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bills: {ex.Message}", "Error");
            }
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var fromDate = FromDatePicker.SelectedDate ?? DateTime.UtcNow.AddDays(-30);
                var toDate = ToDatePicker.SelectedDate ?? DateTime.UtcNow;

                using var context = new POSDbContext();
                var bills = context.Orders
                    .Where(o => o.CreatedAt.Date >= fromDate.Date && o.CreatedAt.Date <= toDate.Date)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                BillsGrid.ItemsSource = bills;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering bills: {ex.Message}", "Error");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadBills();
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentBillGrid.SelectedItem is OrderItem item)
            {
                _currentItems.Remove(item);
                RefreshCurrentBillGrid();
            }
        }

        private void ClearCurrentBill_Click(object sender, RoutedEventArgs e)
        {
            _currentItems.Clear();
            RefreshCurrentBillGrid();
            ServiceChargeBox.Text = "0.00";
        }

        private void SaveBill_Click(object sender, RoutedEventArgs e)
        {
            if (!_currentItems.Any())
            {
                MessageBox.Show("No items in bill", "Validation");
                return;
            }

            try
            {
                using var context = new POSDbContext();

                decimal subtotal = _currentItems.Sum(i => i.Subtotal);
                decimal service = 0m;
                decimal.TryParse(ServiceChargeBox.Text, out service);
                decimal tax = (subtotal + service) * 0.08m;
                decimal total = subtotal + service + tax;

                var order = new Models.Order
                {
                    OrderNumber = $"BILL{DateTime.Now:yyyyMMddHHmmss}",
                    CreatedAt = DateTime.UtcNow,
                    Status = Models.OrderStatus.Completed,
                    SubTotal = subtotal,
                    TaxAmount = tax,
                    Total = total,
                    PaymentMethod = "Cash",
                    IsPaid = true,
                    CompletedAt = DateTime.UtcNow,
                    Items = _currentItems.Select(i => new Models.OrderItem
                    {
                        MenuItemId = i.MenuItemId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        SpecialInstructions = i.SpecialInstructions
                        ,
                        ExtraItemIds = i.ExtraItemIds
                    }).ToList()
                };

                context.Orders.Add(order);
                context.SaveChanges();

                MessageBox.Show($"Bill saved: {order.OrderNumber}\nTotal: LKR {order.Total:F2}", "Success");

                _currentItems.Clear();
                RefreshCurrentBillGrid();
                LoadBills();
                ServiceChargeBox.Text = "0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving bill: {ex.Message}", "Error");
            }
        }

        private void PrintAndSave_Click(object sender, RoutedEventArgs e)
        {
            // Snapshot items to print (because SaveBill clears _currentItems)
            var itemsToPrint = _currentItems.Select(i => new { Name = i.MenuItem?.Name, Quantity = i.Quantity, Subtotal = i.Subtotal }).ToList();

            // Save bill
            SaveBill_Click(sender, e);

            // Prepare a simple printable visual with the snapshot
            var doc = new System.Windows.Documents.FlowDocument();
            doc.PageWidth = 300;
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run("DasKon Cafe - Receipt")));
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"Date: {DateTime.Now:G}")));

            foreach (var it in itemsToPrint)
            {
                doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run($"{it.Name} x{it.Quantity} - {daskoncafe_pos.Utilities.CurrencyFormatter.Format(it.Subtotal)}")));
            }

            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(SubtotalText.Text)));
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(TaxText.Text)));
            doc.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(TotalText.Text)));

            var pd = new System.Windows.Controls.PrintDialog();
            if (pd.ShowDialog() == true)
            {
                var paginator = ((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator;
                pd.PrintDocument(paginator, "Receipt");
            }
        }

        private void ViewBill_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Bill details view would open here", "Info");
        }
    }
}
