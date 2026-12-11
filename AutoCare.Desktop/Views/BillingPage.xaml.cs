using System;
using System.IO;
using System.Linq;
using System.Text;
using AutoCare.Desktop.Models;
using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class BillingPage : Page
{
    private Invoice? _selectedInvoice;

    public BillingPage()
    {
        this.InitializeComponent();
        LoadInvoices();
    }

    private void LoadInvoices()
    {
        var list = BillingService.GetAllInvoices();
        InvoicesListView.ItemsSource = list;

        if (_selectedInvoice != null)
        {
            _selectedInvoice = list.FirstOrDefault(i => i.Id == _selectedInvoice.Id);
            RefreshInvoiceDetails();
        }
    }

    private void InvoicesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedInvoice = InvoicesListView.SelectedItem as Invoice;
        RefreshInvoiceDetails();
    }

    private void RefreshInvoiceDetails()
    {
        if (_selectedInvoice == null)
        {
            EmptyStateText.Visibility = Visibility.Visible;
            InvoiceDetailPanel.Visibility = Visibility.Collapsed;
            return;
        }

        EmptyStateText.Visibility = Visibility.Collapsed;
        InvoiceDetailPanel.Visibility = Visibility.Visible;

        var order = _selectedInvoice.ServiceOrder;
        InvoiceHeaderText.Text = $"{_selectedInvoice.InvoiceNumber}  ({_selectedInvoice.PaymentStatus})";
        CustomerVehicleInfoText.Text = $"Job: {order.OrderNumber}  |  Vehicle: {order.Vehicle.RegistrationNumber}  |  Customer: {order.Vehicle.Customer.FullName}";

        PartsTotalText.Text = $"৳ {_selectedInvoice.PartsTotal:N2}";
        LaborTotalText.Text = $"৳ {_selectedInvoice.LaborTotal:N2}";
        DiscountText.Text = $"- ৳ {_selectedInvoice.DiscountAmount:N2}";
        GrandTotalText.Text = $"৳ {_selectedInvoice.GrandTotal:N2}";

        var paid = _selectedInvoice.Payments.Sum(p => p.AmountPaid);
        var due = _selectedInvoice.GrandTotal - paid;

        PaidAmountText.Text = $"Total Paid: ৳ {paid:N2}";
        BalanceDueText.Text = $"Balance Due: ৳ {due:N2}";
        RecordPaymentBtn.IsEnabled = due > 0;

        InvoiceItemsListView.ItemsSource = order.Items.ToList();
        PaymentsListView.ItemsSource = _selectedInvoice.Payments.ToList();
    }

    private async void GenerateInvoiceBtn_Click(object sender, RoutedEventArgs e)
    {
        var unbilled = BillingService.GetUnbilledOrders();
        if (!unbilled.Any())
        {
            ShowStatus(false, "No unbilled service orders available.");
            return;
        }

        var orderCombo = new ComboBox
        {
            Header = "Select Service Order *",
            ItemsSource = unbilled,
            DisplayMemberPath = "OrderNumber",
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var discountBox = new NumberBox
        {
            Header = "Discount Amount (৳)",
            Value = 0,
            Minimum = 0
        };

        var panel = new StackPanel { Spacing = 12, Children = { orderCombo, discountBox } };

        var dialog = new ContentDialog
        {
            Title = "Generate Customer Invoice",
            Content = panel,
            PrimaryButtonText = "Create Invoice",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            if (orderCombo.SelectedItem is not ServiceOrder selectedOrder) return;
            var discount = double.IsNaN(discountBox.Value) ? 0m : (decimal)discountBox.Value;

            var (success, message) = BillingService.GenerateInvoice(selectedOrder.Id, discount);
            ShowStatus(success, message);
            if (success) LoadInvoices();
        }
    }

    private async void RecordPaymentBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedInvoice == null) return;

        var paid = _selectedInvoice.Payments.Sum(p => p.AmountPaid);
        var due = _selectedInvoice.GrandTotal - paid;

        var amountBox = new NumberBox
        {
            Header = $"Payment Amount (Max ৳ {due:N2}) *",
            Value = (double)due,
            Minimum = 1
        };

        var methodCombo = new ComboBox
        {
            Header = "Payment Method *",
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        methodCombo.Items.Add("Cash");
        methodCombo.Items.Add("Card");
        methodCombo.Items.Add("MobileBanking");

        var panel = new StackPanel { Spacing = 12, Children = { amountBox, methodCombo } };

        var dialog = new ContentDialog
        {
            Title = $"Record Payment — {_selectedInvoice.InvoiceNumber}",
            Content = panel,
            PrimaryButtonText = "Confirm Payment",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = this.XamlRoot
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            var amount = double.IsNaN(amountBox.Value) ? 0m : (decimal)amountBox.Value;
            var method = methodCombo.SelectedItem?.ToString() ?? "Cash";

            var (success, message) = BillingService.RecordPayment(_selectedInvoice.Id, amount, method);
            ShowStatus(success, message);
            if (success) LoadInvoices();
        }
    }

    private void PrintReceiptBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedInvoice == null) return;

        var order = _selectedInvoice.ServiceOrder;
        var sb = new StringBuilder();
        sb.AppendLine("==========================================");
        sb.AppendLine("       AUTOCARE VEHICLE WORKSHOP");
        sb.AppendLine("==========================================");
        sb.AppendLine($"Invoice : {_selectedInvoice.InvoiceNumber}");
        sb.AppendLine($"Job No  : {order.OrderNumber}");
        sb.AppendLine($"Date    : {_selectedInvoice.IssuedDate:dd MMM yyyy hh:mm tt}");
        sb.AppendLine($"Customer: {order.Vehicle.Customer.FullName} ({order.Vehicle.Customer.Phone})");
        sb.AppendLine($"Vehicle : {order.Vehicle.RegistrationNumber} ({order.Vehicle.Make} {order.Vehicle.Model})");
        sb.AppendLine("------------------------------------------");
        foreach (var item in order.Items)
        {
            sb.AppendLine($"{item.Description} x{item.Quantity}  ->  BDT {item.LineTotal:N2}");
        }
        sb.AppendLine("------------------------------------------");
        sb.AppendLine($"Parts Total : BDT {_selectedInvoice.PartsTotal:N2}");
        sb.AppendLine($"Labor Total : BDT {_selectedInvoice.LaborTotal:N2}");
        sb.AppendLine($"Discount    : BDT {_selectedInvoice.DiscountAmount:N2}");
        sb.AppendLine($"GRAND TOTAL : BDT {_selectedInvoice.GrandTotal:N2}");
        sb.AppendLine($"STATUS      : {_selectedInvoice.PaymentStatus}");
        sb.AppendLine("==========================================");

        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var filePath = Path.Combine(desktopPath, $"{_selectedInvoice.InvoiceNumber}.txt");
        File.WriteAllText(filePath, sb.ToString());

        ShowStatus(true, $"Receipt saved to Desktop: {_selectedInvoice.InvoiceNumber}.txt");
    }

    private void ShowStatus(bool success, string message)
    {
        StatusBanner.Severity = success ? InfoBarSeverity.Success : InfoBarSeverity.Error;
        StatusBanner.Title = success ? "Success" : "Error";
        StatusBanner.Message = message;
        StatusBanner.IsOpen = true;
    }
}