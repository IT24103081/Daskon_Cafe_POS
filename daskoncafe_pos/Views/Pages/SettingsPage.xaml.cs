using System;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Linq;
using daskoncafe_pos.Data;
using daskoncafe_pos.Models;
using daskoncafe_pos.Utilities;
using BCrypt.Net;

namespace daskoncafe_pos.Views.Pages
{
    public partial class SettingsPage : Page
    {
        private User _currentUser;
        private Setting? _restaurantNameSetting;
        private Setting? _currencySetting;
        private Setting? _taxRateSetting;

        public SettingsPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadUserSettings();
        }

        private void LoadUserSettings()
        {
            UsernameBox.Text = _currentUser.Username;
            FullNameBox.Text = _currentUser.FullName;
            EmailBox.Text = _currentUser.Email;
            // Load application settings
            try
            {
                using var context = new POSDbContext();
                _restaurantNameSetting = context.Settings.FirstOrDefault(s => s.Key == "RestaurantName");
                _currencySetting = context.Settings.FirstOrDefault(s => s.Key == "Currency");
                _taxRateSetting = context.Settings.FirstOrDefault(s => s.Key == "TaxRate");

                if (_restaurantNameSetting != null)
                    RestaurantNameBox.Text = _restaurantNameSetting.Value;

                if (_currencySetting != null)
                {
                    // Currency is fixed to LKR; ensure combo shows LKR
                    CurrencyCombo.SelectedIndex = 0;
                }

                if (_taxRateSetting != null && decimal.TryParse(_taxRateSetting.Value, out var tr))
                    TaxRateBox.Text = tr.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading system settings: {ex.Message}", "Error");
            }
        }

        private void UpdateProfile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new POSDbContext())
                {
                    var user = context.Users.Find(_currentUser.Id);
                    if (user != null)
                    {
                        user.FullName = FullNameBox.Text;
                        user.Email = EmailBox.Text;
                        context.SaveChanges();
                        MessageBox.Show("Profile updated successfully", "Success");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error");
            }
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string currentPassword = CurrentPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please fill in all password fields", "Validation");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New passwords do not match", "Validation");
                return;
            }

            try
            {
                using (var context = new POSDbContext())
                {
                    var user = context.Users.Find(_currentUser.Id);
                    if (user != null)
                    {
                        bool passwordValid = false;
                        try
                        {
                            passwordValid = BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash);
                        }
                        catch
                        {
                            passwordValid = false;
                        }

                        if (passwordValid)
                        {
                            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                            context.SaveChanges();
                            MessageBox.Show("Password changed successfully", "Success");
                            CurrentPasswordBox.Clear();
                            NewPasswordBox.Clear();
                            ConfirmPasswordBox.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Current password is incorrect", "Error");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error changing password: {ex.Message}", "Error");
            }
        }

        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var context = new POSDbContext();

                // Restaurant Name
                var rn = context.Settings.FirstOrDefault(s => s.Key == "RestaurantName");
                if (rn == null)
                {
                    rn = new Setting { Key = "RestaurantName", Value = RestaurantNameBox.Text };
                    context.Settings.Add(rn);
                }
                else
                {
                    rn.Value = RestaurantNameBox.Text;
                    context.Settings.Update(rn);
                }

                // Currency - locked to LKR, still persist
                var cur = context.Settings.FirstOrDefault(s => s.Key == "Currency");
                if (cur == null)
                {
                    cur = new Setting { Key = "Currency", Value = "LKR" };
                    context.Settings.Add(cur);
                }
                else
                {
                    cur.Value = "LKR";
                    context.Settings.Update(cur);
                }

                // Tax Rate
                var trSetting = context.Settings.FirstOrDefault(s => s.Key == "TaxRate");
                if (trSetting == null)
                {
                    trSetting = new Setting { Key = "TaxRate", Value = TaxRateBox.Text };
                    context.Settings.Add(trSetting);
                }
                else
                {
                    trSetting.Value = TaxRateBox.Text;
                    context.Settings.Update(trSetting);
                }

                context.SaveChanges();

                // Apply runtime changes
                try
                {
                    CurrencyFormatter.DefaultCurrency = "LKR";
                }
                catch { }

                // Update main window title/brand if possible
                try
                {
                    if (Application.Current.MainWindow is MainWindow mw && rn != null)
                    {
                        mw.Dispatcher.Invoke(() => mw.FindName("UserNameDisplay"));
                        // Update header text block
                        var header = mw.FindName("UserNameDisplay") as TextBlock;
                        if (header != null)
                        {
                            header.Text = $"Welcome, {mw.Title}"; // keep original welcome but Title may be used elsewhere
                        }
                        // Also set the displayed business name in sidebar if present
                        var tb = mw.FindName("UserNameDisplay") as TextBlock;
                    }
                }
                catch { }

                MessageBox.Show("Settings saved successfully", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving settings: {ex.Message}", "Error");
            }
        }

        private void BackupDatabase_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var source = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "DasKonCafePOS", "pos_database.db");

                var backupFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "DasKonCafePOS", "Backups");

                if (!Directory.Exists(backupFolder))
                    Directory.CreateDirectory(backupFolder);

                var backup = Path.Combine(backupFolder, $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
                File.Copy(source, backup);
                MessageBox.Show($"Database backed up to:\n{backup}", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error backing up database: {ex.Message}", "Error");
            }
        }

        private void ClearData_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure? This action cannot be undone!", 
                "Confirm Clear All Data", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                MessageBox.Show("This feature would clear all data", "Feature");
            }
        }
    }
}
