using System.Windows;
using daskoncafe_pos.Models;
using daskoncafe_pos.Views;
using daskoncafe_pos.Views.Pages;

namespace daskoncafe_pos
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UserNameDisplay.Text = $"Welcome, {user.FullName}";

            // Load dashboard on startup
            LoadDashboard();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboard();
        }

        private void POSTerminal_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Content = new POSTerminalPage(_currentUser);
        }

        private void WarehouseInventory_Click(object sender, RoutedEventArgs e)
        {
            // Warehouse button removed from UI; keep method for safety but redirect to Stocks
            ContentFrame.Content = new InventoryPage(InventoryLocation.Counter);
        }

        private void CounterStock_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Content = new InventoryPage(InventoryLocation.Counter);
        }

        private void BillsHistory_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Content = new BillsPage();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Content = new SettingsPage(_currentUser);
        }

        private void LoadDashboard()
        {
            ContentFrame.Content = new DashboardPage();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
