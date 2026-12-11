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
        if (tag == "Logout")
        {
            AuthService.Logout();
            Frame.Navigate(typeof(LoginPage));
            return;
        }

        if (tag == "Customers")
        {
            ContentFrame.Navigate(typeof(CustomersPage));
            return;
        }

        if (tag == "Inventory")
        {
            ContentFrame.Navigate(typeof(InventoryPage));
            return;
        }

        if (tag == "ServiceOrders")
        {
            ContentFrame.Navigate(typeof(ServiceOrdersPage));
            return;
        }

        if (tag == "Billing")
        {
            ContentFrame.Navigate(typeof(BillingPage));
            return;
        }

        // We will plug each module's page into this switch as we build them!
        // For now, display a clean placeholder page so every tab works immediately.
        ContentFrame.Navigate(typeof(MainPage), tag);
    }
}