using System;
using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class DashboardPage : Page
{
    public DashboardPage()
    {
        this.InitializeComponent();
        LoadDashboard();
    }

    private void LoadDashboard()
    {
        var user = AuthService.CurrentUser;
        if (user == null) return;

        WelcomeTitleText.Text = $"Welcome back, {user.FullName}";
        RoleSubtitleText.Text = $"Role: {user.Role}  |  {DateTime.Now:dddd, dd MMM yyyy}";

        // Hide financial KPI card for Mechanics per role permissions
        RevenueCard.Visibility = AuthService.CanManageBilling ? Visibility.Visible : Visibility.Collapsed;

        using var db = new AppDbContext();
        var ordersQuery = db.ServiceOrders
            .Include(so => so.Vehicle)
            .AsQueryable();

        if (user.Role == "Mechanic")
        {
            QueueHeaderText.Text = "My Assigned Service Jobs";
            ordersQuery = ordersQuery.Where(so => so.MechanicId == user.Id);
        }

        var orders = ordersQuery.OrderByDescending(so => so.CreatedAt).ToList();

        PendingJobsCountText.Text = orders.Count(o => o.Status == "Pending").ToString();
        ActiveJobsCountText.Text = orders.Count(o => o.Status == "InProgress").ToString();
        LowStockCountText.Text = db.SpareParts.Count(p => p.StockQuantity <= p.MinStockLevel).ToString();

        var totalCollected = db.Payments.Sum(p => (decimal?)p.AmountPaid) ?? 0m;
        TotalRevenueText.Text = $"৳ {totalCollected:N2}";

        RecentOrdersListView.ItemsSource = orders.Take(10).ToList();
    }
}