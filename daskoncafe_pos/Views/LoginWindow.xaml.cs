using System;
using System.Linq;
using System.Windows;
using daskoncafe_pos.Data;
using daskoncafe_pos.Views;
using daskoncafe_pos.Models;
using System.Linq;
using BCrypt.Net;

namespace daskoncafe_pos.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            this.WindowState = WindowState.Maximized;
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var context = new POSDbContext())
                {
                    context.Database.EnsureCreated();
                    // Lightweight schema fixes for older DBs: ensure columns/tables exist
                    try
                    {
                        var dataFolder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DasKonCafePOS");
                        var dbPath = System.IO.Path.Combine(dataFolder, "pos_database.db");
                        var cs = $"Data Source={dbPath}";

                        using var conn = new Microsoft.Data.Sqlite.SqliteConnection(cs);
                        conn.Open();
                        using var cmd = conn.CreateCommand();

                        // Add ExtraItemIds column to MenuItems if missing
                        cmd.CommandText = "PRAGMA table_info('MenuItems');";
                        using (var reader = cmd.ExecuteReader())
                        {
                            bool hasExtraMenuCol = false;
                            while (reader.Read())
                            {
                                var colName = reader[1]?.ToString();
                                if (string.Equals(colName, "ExtraItemIds", StringComparison.OrdinalIgnoreCase))
                                {
                                    hasExtraMenuCol = true;
                                    break;
                                }
                            }
                            reader.Close();

                            if (!hasExtraMenuCol)
                            {
                                cmd.CommandText = "ALTER TABLE MenuItems ADD COLUMN ExtraItemIds TEXT";
                                try { cmd.ExecuteNonQuery(); } catch { }
                            }
                        }

                        // Add ExtraItemIds column to OrderItems if missing
                        cmd.CommandText = "PRAGMA table_info('OrderItems');";
                        using (var reader2 = cmd.ExecuteReader())
                        {
                            bool hasExtraOrderCol = false;
                            while (reader2.Read())
                            {
                                var colName = reader2[1]?.ToString();
                                if (string.Equals(colName, "ExtraItemIds", StringComparison.OrdinalIgnoreCase))
                                {
                                    hasExtraOrderCol = true;
                                    break;
                                }
                            }
                            reader2.Close();

                            if (!hasExtraOrderCol)
                            {
                                cmd.CommandText = "ALTER TABLE OrderItems ADD COLUMN ExtraItemIds TEXT";
                                try { cmd.ExecuteNonQuery(); } catch { }
                            }
                        }

                        // Ensure ExtraItems table exists
                        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS ExtraItems (
                                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                    Name TEXT NOT NULL,
                                                    Price REAL NOT NULL,
                                                    Description TEXT,
                                                    CreatedAt TEXT
                                                );";
                        try { cmd.ExecuteNonQuery(); } catch { }
                    }
                    catch { }

                    // Ensure seeded users exist (useful if the DB was created earlier without the new seed)
                    if (!context.Users.Any(u => u.Username == "cash1"))
                    {
                        context.Users.Add(new User
                        {
                            Username = "cash1",
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword("cash1"),
                            FullName = "Cashier One",
                            Email = "cash1@restaurant.com",
                            Role = "Cashier",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        });
                    }

                    if (!context.Users.Any(u => u.Username == "cashier"))
                    {
                        context.Users.Add(new User
                        {
                            Username = "cashier",
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
                            FullName = "Default Cashier",
                            Email = "cashier@restaurant.com",
                            Role = "Cashier",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        });
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage.Text = "Please enter username and password";
                return;
            }

            try
            {
                using (var context = new POSDbContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.Username == username && u.IsActive);

                    if (user == null)
                    {
                        ErrorMessage.Text = "Invalid username or password";
                        return;
                    }

                    bool passwordValid = false;
                    try
                    {
                        passwordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                    }
                    catch
                    {
                        passwordValid = false;
                    }

                    if (!passwordValid)
                    {
                        ErrorMessage.Text = "Invalid username or password";
                        return;
                    }

                    // Update last login
                    user.LastLogin = DateTime.UtcNow;
                    context.SaveChanges();

                    // Open main window
                    MainWindow mainWindow = new MainWindow(user);
                    mainWindow.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = $"Login error: {ex.Message}";
            }
        }
    }
}

