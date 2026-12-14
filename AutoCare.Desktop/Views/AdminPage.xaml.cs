using System;
using System.IO;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;
using AutoCare.Desktop.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class AdminPage : Page
{
    private User? _selectedUser;

    public AdminPage()
    {
        this.InitializeComponent();
        LoadUsers();
    }

    private void LoadUsers()
    {
        using var db = new AppDbContext();
        var query = db.Users.AsQueryable();

        if (PendingOnlyCheck.IsChecked == true)
        {
            query = query.Where(u => !u.IsActive);
        }

        // Order by IsActive ascending so False (Pending Approval) rows appear at the very top!
        var users = query
            .OrderBy(u => u.IsActive)
            .ThenBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .ToList();

        UsersListView.ItemsSource = users;
        _selectedUser = null;
        UpdateActionButtonsState();
    }

    private void UpdateActionButtonsState()
    {
        bool hasSelection = _selectedUser != null;
        UpdateUserBtn.IsEnabled = hasSelection;
        DeleteUserBtn.IsEnabled = hasSelection;
    }

    private void UsersListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedUser = UsersListView.SelectedItem as User;
        UpdateActionButtonsState();
    }

    private void PendingOnlyCheck_Changed(object sender, RoutedEventArgs e) => LoadUsers();

    // 1. REFRESH BUTTON
    private void RefreshBtn_Click(object sender, RoutedEventArgs e)
    {
        LoadUsers();
        ShowStatus(true, "Staff list refreshed from database.");
    }

    // 2. CREATE BUTTON
    private async void CreateUserBtn_Click(object sender, RoutedEventArgs e)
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
            Title = "Create Approved Staff Account",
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
                IsActive = true // Created directly by Super Admin -> immediately active
            });

            db.SaveChanges();
            ShowStatus(true, $"Staff account '{uname}' created and activated.");
            LoadUsers();
        }
    }

    // 3. APPROVE / UPDATE BUTTON
    private async void UpdateUserBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedUser == null) return;

        var nameBox = new TextBox { Header = "Full Name *", Text = _selectedUser.FullName };
        var phoneBox = new TextBox { Header = "Phone", Text = _selectedUser.Phone ?? string.Empty };

        var roleCombo = new ComboBox { Header = "Assigned Role *", HorizontalAlignment = HorizontalAlignment.Stretch };
        string[] roles = { "Admin", "Manager", "Receptionist", "Mechanic" };
        foreach (var r in roles) roleCombo.Items.Add(r);
        roleCombo.SelectedItem = _selectedUser.Role;

        var approvalSwitch = new ToggleSwitch
        {
            Header = "Account Access (Approve / Suspend)",
            OnContent = "Approved (Can Log In)",
            OffContent = "Pending / Suspended (Blocked)",
            IsOn = _selectedUser.IsActive
        };

        var resetPassBox = new PasswordBox
        {
            Header = "Reset Password (Leave blank to keep current)",
            PlaceholderText = "Optional new password"
        };

        var panel = new StackPanel
        {
            Spacing = 12,
            Children = { nameBox, phoneBox, roleCombo, approvalSwitch, resetPassBox }
        };

        var dialog = new ContentDialog
        {
            Title = $"Manage User — {_selectedUser.Username}",
            Content = panel,
            PrimaryButtonText = "Save Changes",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                ShowStatus(false, "Full Name cannot be empty.");
                return;
            }

            // Safety check: prevent Super Admin from locking themselves out
            if (_selectedUser.Id == AuthService.CurrentUser?.Id && !approvalSwitch.IsOn)
            {
                ShowStatus(false, "You cannot suspend your own active Super Admin account.");
                return;
            }

            using var db = new AppDbContext();
            var userInDb = db.Users.Find(_selectedUser.Id);
            if (userInDb == null) return;

            userInDb.FullName = nameBox.Text.Trim();
            userInDb.Phone = string.IsNullOrWhiteSpace(phoneBox.Text) ? null : phoneBox.Text.Trim();
            userInDb.Role = roleCombo.SelectedItem?.ToString() ?? userInDb.Role;
            userInDb.IsActive = approvalSwitch.IsOn;

            if (!string.IsNullOrWhiteSpace(resetPassBox.Password))
            {
                userInDb.PasswordHash = DbSeeder.HashPassword(resetPassBox.Password.Trim());
            }

            db.SaveChanges();
            ShowStatus(true, $"Updated '{userInDb.Username}' (Approved: {userInDb.IsActive}, Role: {userInDb.Role}).");
            LoadUsers();
        }
    }

    // 4. DELETE BUTTON
    private async void DeleteUserBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedUser == null) return;

        if (_selectedUser.Id == AuthService.CurrentUser?.Id)
        {
            ShowStatus(false, "You cannot delete your own currently logged-in Admin account.");
            return;
        }

        var confirmDialog = new ContentDialog
        {
            Title = "Confirm User Deletion",
            Content = $"Are you sure you want to permanently delete '{_selectedUser.FullName}' ({_selectedUser.Username})?",
            PrimaryButtonText = "Delete User",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = this.XamlRoot
        };

        if (await confirmDialog.ShowAsync() != ContentDialogResult.Primary) return;

        try
        {
            using var db = new AppDbContext();
            var userInDb = db.Users.Find(_selectedUser.Id);
            if (userInDb == null) return;

            db.Users.Remove(userInDb);
            db.SaveChanges();

            ShowStatus(true, $"User '{_selectedUser.Username}' deleted.");
            LoadUsers();
        }
        catch (DbUpdateException)
        {
            // Triggered if the user already has assigned ServiceOrders or Payments (OnDelete.Restrict)
            ShowStatus(false, "Cannot delete this user because they have linked service orders or payment history. Use 'Approve / Update' to suspend their access instead.");
        }
    }

    // 5. DATABASE BACKUP BUTTON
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