using System;
using System.Collections.Generic;
using System.Linq;
using AutoCare.Desktop.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class ReportsPage : Page
{
    public ReportsPage()
    {
        this.InitializeComponent();
        FromDatePicker.Date = DateTimeOffset.Now.AddMonths(-1);
        ToDatePicker.Date = DateTimeOffset.Now;
        RunReports();
    }

    private void GenerateReportBtn_Click(object sender, RoutedEventArgs e) => RunReports();

    private void RunReports()
    {
        var from = (FromDatePicker.Date ?? DateTimeOffset.Now.AddMonths(-1)).Date;
        var to = (ToDatePicker.Date ?? DateTimeOffset.Now).Date.AddDays(1).AddTicks(-1);

        using var db = new AppDbContext();

        var invoices = db.Invoices
            .Where(i => i.IssuedDate >= from && i.IssuedDate <= to)
            .ToList();

        var payments = db.Payments
            .Where(p => p.PaymentDate >= from && p.PaymentDate <= to)
            .ToList();

        RepInvoicedText.Text = $"৳ {invoices.Sum(i => i.GrandTotal):N2}";
        RepCollectedText.Text = $"৳ {payments.Sum(p => p.AmountPaid):N2}";
        RepPartsRevText.Text = $"৳ {invoices.Sum(i => i.PartsTotal):N2}";
        RepLaborRevText.Text = $"৳ {invoices.Sum(i => i.LaborTotal):N2}";

        // Mechanic Performance
        var mechanics = db.Users.Where(u => u.Role == "Mechanic").ToList();
        var orders = db.ServiceOrders
            .Include(so => so.Items)
            .Where(so => so.CreatedAt >= from && so.CreatedAt <= to)
            .ToList();

        var mechLines = new List<string>();
        foreach (var m in mechanics)
        {
            var mOrders = orders.Where(o => o.MechanicId == m.Id).ToList();
            var completed = mOrders.Count(o => o.Status is "Completed" or "Delivered");
            var laborGenerated = mOrders.SelectMany(o => o.Items).Where(i => i.ItemType == "Labor").Sum(i => i.LineTotal);
            mechLines.Add($"{m.FullName}: {mOrders.Count} assigned | {completed} completed | Labor: ৳ {laborGenerated:N2}");
        }
        MechanicReportList.ItemsSource = mechLines.Any() ? mechLines : new List<string> { "No mechanic records found." };

        // Service & Inventory Snapshot
        var parts = db.SpareParts.ToList();
        var stockValue = parts.Sum(p => p.UnitPrice * p.StockQuantity);
        var lowStockCount = parts.Count(p => p.StockQuantity <= p.MinStockLevel);

        InventoryServiceReportList.ItemsSource = new List<string>
        {
            $"Total Jobs in Period: {orders.Count} (Completed/Delivered: {orders.Count(o => o.Status is "Completed" or "Delivered")})",
            $"Total Spare Parts SKUs: {parts.Count}",
            $"Total Stock Valuation: ৳ {stockValue:N2}",
            $"Parts Below Minimum Stock: {lowStockCount}"
        };
    }
}