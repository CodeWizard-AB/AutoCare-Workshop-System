using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Desktop.Views;

public sealed partial class RegisterPage : Page
{
    public RegisterPage()
    {
        this.InitializeComponent();
    }

    private void SubmitBtn_Click(object sender, RoutedEventArgs e)
    {
        StatusBanner.IsOpen = false;

        var selectedRole = (RoleCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Mechanic";

        var (success, message) = AuthService.RegisterUser(
            FullNameBox.Text,
            UsernameBox.Text,
            PasswordBox.Password,
            ConfirmPasswordBox.Password,
            selectedRole,
            PhoneBox.Text);

        StatusBanner.Severity = success ? InfoBarSeverity.Success : InfoBarSeverity.Error;
        StatusBanner.Title = success ? "Registration Submitted" : "Registration Error";
        StatusBanner.Message = message;
        StatusBanner.IsOpen = true;

        if (success)
        {
            // Clear inputs and disable duplicate submission
            FullNameBox.Text = string.Empty;
            UsernameBox.Text = string.Empty;
            PhoneBox.Text = string.Empty;
            PasswordBox.Password = string.Empty;
            ConfirmPasswordBox.Password = string.Empty;
            SubmitBtn.IsEnabled = false;
        }
    }

    private void BackToLoginBtn_Click(object sender, RoutedEventArgs e)
    {
        if (Frame.CanGoBack)
        {
            Frame.GoBack();
        }
        else
        {
            Frame.Navigate(typeof(LoginPage));
        }
    }
}