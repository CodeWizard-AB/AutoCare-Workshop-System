using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class ShellPage : Page
{
    public ShellPage()
    {
        this.InitializeComponent();
        ApplyRolePermissions();
    }

    private void ApplyRolePermissions()
    {
        var user = AuthService.CurrentUser;
        if (user == null)
        {
            Frame.Navigate(typeof(LoginPage));
            return;
        }

        UserBadgeItem.Content = $"{user.FullName} ({user.Role})";

        // Enforce proposal RBAC rules
        NavAdmin.Visibility = AuthService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        NavReports.Visibility = AuthService.IsManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;
        NavBilling.Visibility = AuthService.CanManageBilling ? Visibility.Visible : Visibility.Collapsed;
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item) return;

        var tag = item.Tag?.ToString();
        switch (tag)
        {
            case "Logout":
                AuthService.Logout();
                Frame.Navigate(typeof(LoginPage));
                break;
            case "Dashboard":
                ContentFrame.Navigate(typeof(DashboardPage));
                break;
            case "Customers":
                ContentFrame.Navigate(typeof(CustomersPage));
                break;
            case "ServiceOrders":
                ContentFrame.Navigate(typeof(ServiceOrdersPage));
                break;
            case "Inventory":
                ContentFrame.Navigate(typeof(InventoryPage));
                break;
            case "Billing":
                ContentFrame.Navigate(typeof(BillingPage));
                break;
            case "Reports":
                ContentFrame.Navigate(typeof(ReportsPage));
                break;
            case "Admin":
                ContentFrame.Navigate(typeof(AdminPage));
                break;
        }
    }
}