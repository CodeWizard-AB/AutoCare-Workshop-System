using System;
using System.Collections.Generic;
using System.Linq;
using AutoCare.Desktop.Models;
using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class ServiceOrdersPage : Page
{
    private ServiceOrder? _selectedOrder;
    private List<User> _mechanics = new();

    public ServiceOrdersPage()
    {
        this.InitializeComponent();
        ApplyRolePermissions();
        _mechanics = ServiceOrderService.GetActiveMechanics();
        MechanicAssignCombo.ItemsSource = _mechanics;
        LoadOrders();
    }

    private void ApplyRolePermissions()
    {
        // Mechanics do not create brand-new orders or reassign mechanics; front desk/managers do
        NewOrderBtn.Visibility = AuthService.CanManageBilling ? Visibility.Visible : Visibility.Collapsed;
        MechanicAssignCombo.IsEnabled = AuthService.CanManageBilling;
    }

    private void LoadOrders()
    {
        var filter = (StatusFilterCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var orders = ServiceOrderService.GetOrders(filter);
        OrdersListView.ItemsSource = orders;

        if (_selectedOrder != null)
        {
            _selectedOrder = orders.FirstOrDefault(o => o.Id == _selectedOrder.Id);
            RefreshOrderDetails();
        }
    }

    private void StatusFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OrdersListView != null) LoadOrders();
    }

    private void OrdersListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedOrder = OrdersListView.SelectedItem as ServiceOrder;
        RefreshOrderDetails();
    }

    private void RefreshOrderDetails()
    {
        if (_selectedOrder == null)
        {
            EmptyStateText.Visibility = Visibility.Visible;
            JobDetailPanel.Visibility = Visibility.Collapsed;
            return;
        }

        EmptyStateText.Visibility = Visibility.Collapsed;
        JobDetailPanel.Visibility = Visibility.Visible;

        JobTitleText.Text = $"{_selectedOrder.OrderNumber} — {_selectedOrder.Vehicle.RegistrationNumber}";
        JobVehicleCustomerText.Text = $"{_selectedOrder.Vehicle.Make} {_selectedOrder.Vehicle.Model}  |  Owner: {_selectedOrder.Vehicle.Customer.FullName} ({_selectedOrder.Vehicle.Customer.Phone})";
        ComplaintDisplayText.Text = $"Complaint: {_selectedOrder.CustomerComplaint}";
        InspectionNotesBox.Text = _selectedOrder.InspectionNotes ?? string.Empty;

        // Match status ComboBox item
        foreach (ComboBoxItem item in JobStatusCombo.Items)
        {
            if (item.Content?.ToString() == _selectedOrder.Status)
            {
                JobStatusCombo.SelectedItem = item;
                break;
            }
        }

        MechanicAssignCombo.SelectedItem = _mechanics.FirstOrDefault(m => m.Id == _selectedOrder.MechanicId);

        var items = _selectedOrder.Items.ToList();
        LineItemsListView.ItemsSource = items;
        var runningTotal = items.Sum(i => i.LineTotal);
        JobTotalPreviewText.Text = $"Subtotal: ৳ {runningTotal:N2}";
    }

    private async void NewOrderBtn_Click(object sender, RoutedEventArgs e)
    {
        var vehicles = ServiceOrderService.GetAllVehicles();
        if (!vehicles.Any())
        {
            ShowStatus(false, "Register at least one Customer and Vehicle first.");
            return;
        }

        var vehicleCombo = new ComboBox
        {
            Header = "Select Vehicle *",
            ItemsSource = vehicles,
            DisplayMemberPath = "RegistrationNumber",
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var mechCombo = new ComboBox
        {
            Header = "Assign Mechanic (Optional)",
            ItemsSource = _mechanics,
            DisplayMemberPath = "FullName",
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var odometerBox = new NumberBox { Header = "Current Odometer (km)", Value = 0, Minimum = 0 };
        var complaintBox = new TextBox
        {
            Header = "Customer Complaint / Service Requested *",
            PlaceholderText = "e.g. Engine oil change, brake pad noise check",
            AcceptsReturn = true,
            Height = 72
        };

        var panel = new StackPanel { Spacing = 12, Children = { vehicleCombo, mechCombo, odometerBox, complaintBox } };

        var dialog = new ContentDialog
        {
            Title = "Create New Service Order",
            Content = panel,
            PrimaryButtonText = "Create Job Card",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            if (vehicleCombo.SelectedItem is not Vehicle selectedVehicle) return;
            var selectedMech = mechCombo.SelectedItem as User;
            var odo = double.IsNaN(odometerBox.Value) ? 0 : (int)odometerBox.Value;

            var (success, message) = ServiceOrderService.CreateServiceOrder(
                selectedVehicle.Id, selectedMech?.Id, complaintBox.Text, odo);

            ShowStatus(success, message);
            if (success) LoadOrders();
        }
    }

    private void SaveJobDetailsBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedOrder == null) return;

        var status = (JobStatusCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? _selectedOrder.Status;
        var mech = MechanicAssignCombo.SelectedItem as User;

        var (success, message) = ServiceOrderService.UpdateJobDetails(
            _selectedOrder.Id, mech?.Id, status, InspectionNotesBox.Text);

        ShowStatus(success, message);
        if (success) LoadOrders();
    }

    private async void AddPartItemBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedOrder == null) return;

        var parts = InventoryService.GetParts().Where(p => p.StockQuantity > 0).ToList();
        if (!parts.Any())
        {
            ShowStatus(false, "No spare parts with available stock found in Inventory.");
            return;
        }

        var partCombo = new ComboBox
        {
            Header = "Select Spare Part (In Stock) *",
            ItemsSource = parts,
            DisplayMemberPath = "Name",
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var qtyBox = new NumberBox { Header = "Quantity Used *", Value = 1, Minimum = 1 };

        var panel = new StackPanel { Spacing = 12, Children = { partCombo, qtyBox } };

        var dialog = new ContentDialog
        {
            Title = $"Add Spare Part to {_selectedOrder.OrderNumber}",
            Content = panel,
            PrimaryButtonText = "Add & Deduct Stock",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            if (partCombo.SelectedItem is not SparePart part) return;
            var qty = double.IsNaN(qtyBox.Value) ? 1 : (int)qtyBox.Value;

            var (success, message) = ServiceOrderService.AddPartItem(_selectedOrder.Id, part.Id, qty);
            ShowStatus(success, message);
            if (success) LoadOrders();
        }
    }

    private async void AddLaborItemBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedOrder == null) return;

        var descBox = new TextBox { Header = "Labor / Service Description *", PlaceholderText = "e.g. Full Engine Tune-up & Oil Filter Replacement" };
        var chargeBox = new NumberBox { Header = "Labor Charge (৳) *", Value = 500, Minimum = 0 };

        var panel = new StackPanel { Spacing = 12, Children = { descBox, chargeBox } };

        var dialog = new ContentDialog
        {
            Title = $"Add Labor Charge to {_selectedOrder.OrderNumber}",
            Content = panel,
            PrimaryButtonText = "Add Labor",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var charge = double.IsNaN(chargeBox.Value) ? 0m : (decimal)chargeBox.Value;
            var (success, message) = ServiceOrderService.AddLaborItem(_selectedOrder.Id, descBox.Text, charge);
            ShowStatus(success, message);
            if (success) LoadOrders();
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