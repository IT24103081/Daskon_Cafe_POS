using System;
using System.Linq;
using System.Windows.Controls;
using daskoncafe_pos.Data;
using Microsoft.EntityFrameworkCore;

namespace daskoncafe_pos.Views.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var context = new POSDbContext())
                {
                    var today = DateTime.UtcNow.Date;
                    var todayOrders = context.Orders
                        .Where(o => o.CreatedAt.Date == today && o.IsPaid)
                        .Include(o => o.Items)
                        .ToList();

                    // Revenue
                    decimal revenue = todayOrders.Sum(o => o.Total);
                    RevenueText.Text = daskoncafe_pos.Utilities.CurrencyFormatter.Format(revenue);

                    // Bills count
                    BillsCountText.Text = todayOrders.Count.ToString();

                    // Items sold
                    int itemsSold = 0;
                    try
                    {
                        // Sum quantities, including orders that may have extras stored in CSV
                        itemsSold = todayOrders.SelectMany(o => o.Items).Sum(oi => oi.Quantity);
                    }
                    catch { itemsSold = todayOrders.SelectMany(o => o.Items).Count(); }
                    ItemsSoldText.Text = itemsSold.ToString();

                    // Stock alerts
                    var lowStockItems = context.InventoryItems
                        .Where(i => i.IsActive && (i.WarehouseQuantity + i.CounterQuantity) <= i.ReorderLevel)
                        .ToList();
                    StockAlertsText.Text = lowStockItems.Count.ToString();

                    // Recent bills
                    var recentBills = todayOrders.OrderByDescending(o => o.CreatedAt).Take(10).ToList();
                    RecentBillsGrid.ItemsSource = recentBills;

                    // Stock alerts grid
                    StockAlertsGrid.ItemsSource = lowStockItems;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error");
            }
        }
    }
}
