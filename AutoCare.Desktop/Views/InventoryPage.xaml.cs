using System;
using System.Linq;
using AutoCare.Desktop.Models;
using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class InventoryPage : Page
{
    public InventoryPage()
    {
        this.InitializeComponent();
        ApplyRolePermissions();
        RefreshAll();
    }

    private void ApplyRolePermissions()
    {
        // Only Admin and Manager can add/restock parts or add suppliers per proposal
        var canManage = AuthService.IsManagerOrAdmin;
        AddPartBtn.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        RestockBtn.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        AddSupplierBtn.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
    }

    private void RefreshAll()
    {
        LoadParts();
        SuppliersListView.ItemsSource = InventoryService.GetSuppliers();
        PurchaseOrdersListView.ItemsSource = InventoryService.GetPurchaseOrders();

        var lowCount = InventoryService.GetLowStockCount();
        if (lowCount > 0)
        {
            LowStockBanner.Message = $"{lowCount} spare part(s) are at or below minimum stock level.";
            LowStockBanner.IsOpen = true;
        }
        else
        {
            LowStockBanner.IsOpen = false;
        }
    }

    private void LoadParts()
    {
        var onlyLow = LowStockFilterCheck.IsChecked == true;
        PartsListView.ItemsSource = InventoryService.GetParts(PartSearchBox.Text, onlyLow);
    }

    private void PartSearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadParts();
    private void LowStockFilter_Changed(object sender, RoutedEventArgs e) => LoadParts();

    private async void AddPartBtn_Click(object sender, RoutedEventArgs e)
    {
        var codeBox = new TextBox { Header = "Part Code (SKU) *", PlaceholderText = "e.g. OIL-5W30-4L" };
        var nameBox = new TextBox { Header = "Part Name *", PlaceholderText = "e.g. Synthetic Engine Oil 5W-30 (4L)" };
        var catBox = new TextBox { Header = "Category", PlaceholderText = "e.g. Lubricants, Brakes, Filters" };
        var priceBox = new NumberBox { Header = "Selling Unit Price (৳)", Value = 0, Minimum = 0 };
        var stockBox = new NumberBox { Header = "Initial Stock Quantity", Value = 10, Minimum = 0 };
        var minBox = new NumberBox { Header = "Low-Stock Alert Threshold", Value = 5, Minimum = 0 };

        var panel = new StackPanel { Spacing = 10, Children = { codeBox, nameBox, catBox, priceBox, stockBox, minBox } };

        var dialog = new ContentDialog
        {
            Title = "Add New Spare Part",
            Content = new ScrollViewer { Content = panel, MaxHeight = 440 },
            PrimaryButtonText = "Save Part",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var price = double.IsNaN(priceBox.Value) ? 0m : (decimal)priceBox.Value;
            var stock = double.IsNaN(stockBox.Value) ? 0 : (int)stockBox.Value;
            var min = double.IsNaN(minBox.Value) ? 5 : (int)minBox.Value;

            var (success, message) = InventoryService.AddSparePart(
                codeBox.Text, nameBox.Text, catBox.Text, price, stock, min);

            ShowStatus(success, message);
            if (success) RefreshAll();
        }
    }

    private async void AddSupplierBtn_Click(object sender, RoutedEventArgs e)
    {
        var companyBox = new TextBox { Header = "Company Name *", PlaceholderText = "e.g. Dhaka Auto Parts Ltd." };
        var contactBox = new TextBox { Header = "Contact Person", PlaceholderText = "e.g. Kamal Uddin" };
        var phoneBox = new TextBox { Header = "Phone *", PlaceholderText = "e.g. 01811223344" };
        var emailBox = new TextBox { Header = "Email", PlaceholderText = "Optional" };
        var addressBox = new TextBox { Header = "Address", PlaceholderText = "e.g. Tejgaon Industrial Area, Dhaka" };

        var panel = new StackPanel { Spacing = 10, Children = { companyBox, contactBox, phoneBox, emailBox, addressBox } };

        var dialog = new ContentDialog
        {
            Title = "Register Supplier",
            Content = panel,
            PrimaryButtonText = "Save Supplier",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var (success, message) = InventoryService.AddSupplier(
                companyBox.Text, contactBox.Text, phoneBox.Text, emailBox.Text, addressBox.Text);

            ShowStatus(success, message);
            if (success) RefreshAll();
        }
    }

    private async void RestockBtn_Click(object sender, RoutedEventArgs e)
    {
        var suppliers = InventoryService.GetSuppliers();
        var parts = InventoryService.GetParts();

        if (!suppliers.Any() || !parts.Any())
        {
            ShowStatus(false, "Please register at least one Supplier and one Spare Part before restocking.");
            return;
        }

        var supplierCombo = new ComboBox
        {
            Header = "Select Supplier *",
            ItemsSource = suppliers,
            DisplayMemberPath = "CompanyName",
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var partCombo = new ComboBox
        {
            Header = "Select Spare Part *",
            ItemsSource = parts,
            DisplayMemberPath = "Name",
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var qtyBox = new NumberBox { Header = "Quantity Received *", Value = 10, Minimum = 1 };
        var costBox = new NumberBox { Header = "Purchase Unit Cost (৳)", Value = 0, Minimum = 0 };

        var panel = new StackPanel { Spacing = 12, Children = { supplierCombo, partCombo, qtyBox, costBox } };

        var dialog = new ContentDialog
        {
            Title = "Record Restock Purchase Order",
            Content = panel,
            PrimaryButtonText = "Confirm Restock",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            if (supplierCombo.SelectedItem is not Supplier selectedSupplier ||
                partCombo.SelectedItem is not SparePart selectedPart) return;

            var qty = double.IsNaN(qtyBox.Value) ? 1 : (int)qtyBox.Value;
            var cost = double.IsNaN(costBox.Value) ? 0m : (decimal)costBox.Value;

            var (success, message) = InventoryService.CreateAndReceiveRestock(
                selectedSupplier.Id, selectedPart.Id, qty, cost);

            ShowStatus(success, message);
            if (success) RefreshAll();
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