using AutoCare.Desktop.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace AutoCare.Desktop.Views;

public sealed partial class LoginPage : Page
{
    public LoginPage()
    {
        this.InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        AttemptLogin();
    }

    private void PasswordBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            AttemptLogin();
        }
    }

    private void AttemptLogin()
    {
        ErrorBanner.IsOpen = false;

        if (AuthService.Login(UsernameBox.Text, PasswordBox.Password))
        {
            Frame.Navigate(typeof(ShellPage));
        }
        else
        {
            ErrorBanner.IsOpen = true;
        }
    }
}