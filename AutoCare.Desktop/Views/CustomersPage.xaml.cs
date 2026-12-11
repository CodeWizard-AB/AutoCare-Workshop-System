using System;
using System.Linq;
using AutoCare.Desktop.Models;
using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class CustomersPage : Page
{
    private Customer? _selectedCustomer;

    public CustomersPage()
    {
        this.InitializeComponent();
        ApplyRolePermissions();
        LoadCustomers();
    }

    private void ApplyRolePermissions()
    {
        // Mechanics have read-only access to Customers & Vehicles per proposal
        var canEdit = AuthService.CanManageBilling;
        AddCustomerBtn.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        AddVehicleBtn.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LoadCustomers(string? search = null)
    {
        var list = CustomerService.SearchCustomers(search);
        CustomersListView.ItemsSource = list;

        if (_selectedCustomer != null)
        {
            _selectedCustomer = list.FirstOrDefault(c => c.Id == _selectedCustomer.Id);
            RefreshCustomerDetails();
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadCustomers(SearchBox.Text);
    }

    private void CustomersListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedCustomer = CustomersListView.SelectedItem as Customer;
        RefreshCustomerDetails();
    }

    private void RefreshCustomerDetails()
    {
        if (_selectedCustomer == null)
        {
            EmptyStateText.Visibility = Visibility.Visible;
            DetailsPanel.Visibility = Visibility.Collapsed;
            return;
        }

        EmptyStateText.Visibility = Visibility.Collapsed;
        DetailsPanel.Visibility = Visibility.Visible;

        SelectedCustomerName.Text = _selectedCustomer.FullName;
        SelectedCustomerContact.Text = $"Phone: {_selectedCustomer.Phone}  |  Email: {_selectedCustomer.Email ?? "N/A"}  |  Address: {_selectedCustomer.Address ?? "N/A"}";

        VehiclesListView.ItemsSource = _selectedCustomer.Vehicles.ToList();
        HistoryListView.ItemsSource = null;
        HistoryHeader.Text = "Vehicle Service History";

        if (_selectedCustomer.Vehicles.Any())
        {
            VehiclesListView.SelectedIndex = 0;
        }
    }

    private void VehiclesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (VehiclesListView.SelectedItem is not Vehicle vehicle) return;

        HistoryHeader.Text = $"Service History — {vehicle.RegistrationNumber} ({vehicle.Make} {vehicle.Model})";
        var history = CustomerService.GetVehicleHistory(vehicle.Id);
        HistoryListView.ItemsSource = history;
    }

    private async void AddCustomerBtn_Click(object sender, RoutedEventArgs e)
    {
        var nameBox = new TextBox { Header = "Full Name *", PlaceholderText = "e.g. Rafiqul Islam" };
        var phoneBox = new TextBox { Header = "Phone Number *", PlaceholderText = "e.g. 01711223344" };
        var emailBox = new TextBox { Header = "Email", PlaceholderText = "Optional" };
        var addressBox = new TextBox { Header = "Address", PlaceholderText = "e.g. Uttara, Dhaka" };

        var panel = new StackPanel { Spacing = 12, Children = { nameBox, phoneBox, emailBox, addressBox } };

        var dialog = new ContentDialog
        {
            Title = "Register New Customer",
            Content = panel,
            PrimaryButtonText = "Save Customer",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var (success, message) = CustomerService.AddCustomer(nameBox.Text, phoneBox.Text, emailBox.Text, addressBox.Text);
            ShowStatus(success, message);
            if (success) LoadCustomers(SearchBox.Text);
        }
    }

    private async void AddVehicleBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedCustomer == null) return;

        var regBox = new TextBox { Header = "Registration Number *", PlaceholderText = "e.g. DHAKA-METRO-GA-15-4821" };
        var makeBox = new TextBox { Header = "Make *", PlaceholderText = "e.g. Toyota" };
        var modelBox = new TextBox { Header = "Model *", PlaceholderText = "e.g. Corolla Axio" };
        var yearBox = new NumberBox { Header = "Model Year", Value = DateTime.Now.Year, Minimum = 1970, Maximum = 2030 };
        var colorBox = new TextBox { Header = "Color", PlaceholderText = "e.g. Silver" };
        var mileageBox = new NumberBox { Header = "Current Mileage (km)", Value = 0, Minimum = 0 };

        var panel = new StackPanel { Spacing = 10, Children = { regBox, makeBox, modelBox, yearBox, colorBox, mileageBox } };

        var dialog = new ContentDialog
        {
            Title = $"Register Vehicle for {_selectedCustomer.FullName}",
            Content = new ScrollViewer { Content = panel, MaxHeight = 420 },
            PrimaryButtonText = "Save Vehicle",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var (success, message) = CustomerService.AddVehicle(
                _selectedCustomer.Id,
                regBox.Text,
                makeBox.Text,
                modelBox.Text,
                (int)yearBox.Value,
                colorBox.Text,
                (int)mileageBox.Value);

            ShowStatus(success, message);
            if (success) LoadCustomers(SearchBox.Text);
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