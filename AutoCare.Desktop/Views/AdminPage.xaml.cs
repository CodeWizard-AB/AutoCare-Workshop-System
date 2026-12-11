using System;
using System.IO;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class AdminPage : Page
{
    public AdminPage()
    {
        this.InitializeComponent();
        LoadUsers();
    }

    private void LoadUsers()
    {
        using var db = new AppDbContext();
        UsersListView.ItemsSource = db.Users.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToList();
    }

    private async void AddUserBtn_Click(object sender, RoutedEventArgs e)
    {
        var nameBox = new TextBox { Header = "Full Name *", PlaceholderText = "e.g. Tariqul Hasan" };
        var userBox = new TextBox { Header = "Username *", PlaceholderText = "e.g. tariq" };
        var passBox = new PasswordBox { Header = "Password *", PlaceholderText = "Set login password" };
        var phoneBox = new TextBox { Header = "Phone", PlaceholderText = "e.g. 01712345678" };

        var roleCombo = new ComboBox { Header = "Role *", SelectedIndex = 3, HorizontalAlignment = HorizontalAlignment.Stretch };
        roleCombo.Items.Add("Admin");
        roleCombo.Items.Add("Manager");
        roleCombo.Items.Add("Receptionist");
        roleCombo.Items.Add("Mechanic");

        var panel = new StackPanel { Spacing = 10, Children = { nameBox, userBox, passBox, roleCombo, phoneBox } };

        var dialog = new ContentDialog
        {
            Title = "Create Staff Account",
            Content = panel,
            PrimaryButtonText = "Create User",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text) || string.IsNullOrWhiteSpace(userBox.Text) || string.IsNullOrWhiteSpace(passBox.Password))
            {
                ShowStatus(false, "Full Name, Username, and Password are required.");
                return;
            }

            using var db = new AppDbContext();
            var uname = userBox.Text.Trim().ToLower();
            if (db.Users.Any(u => u.Username == uname))
            {
                ShowStatus(false, $"Username '{uname}' is already taken.");
                return;
            }

            db.Users.Add(new User
            {
                FullName = nameBox.Text.Trim(),
                Username = uname,
                PasswordHash = DbSeeder.HashPassword(passBox.Password.Trim()),
                Role = roleCombo.SelectedItem?.ToString() ?? "Mechanic",
                Phone = string.IsNullOrWhiteSpace(phoneBox.Text) ? null : phoneBox.Text.Trim(),
                IsActive = true
            });

            db.SaveChanges();
            ShowStatus(true, $"Staff account '{uname}' created.");
            LoadUsers();
        }
    }

    private void BackupDbBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var backupDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AutoCareBackups");
            Directory.CreateDirectory(backupDir);
            var backupPath = Path.Combine(backupDir, $"AutoCareDb_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

            using var db = new AppDbContext();
            var sql = $"BACKUP DATABASE [AutoCareDb] TO DISK = N'{backupPath}' WITH FORMAT, INIT, NAME = N'AutoCare Full Backup';";
            db.Database.ExecuteSqlRaw(sql);

            ShowStatus(true, $"Database backup saved to: {backupPath}");
        }
        catch (Exception ex)
        {
            ShowStatus(false, $"Backup failed: {ex.Message}");
        }
    }

    private void ShowStatus(bool success, string message)
    {
        StatusBanner.Severity = success ? InfoBarSeverity.Success : InfoBarSeverity.Error;
        StatusBanner.Title = success ? "Success" : "Error";
        StatusBanner.Message = message;
        StatusBanner.IsOpen = true;
    }
}