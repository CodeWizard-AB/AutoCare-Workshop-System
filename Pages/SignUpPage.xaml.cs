
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Pages
{
    public sealed partial class SignUpPage : Page
    {
        public SignUpPage()
        {
            this.InitializeComponent();
        }

        private void GoToLogin_Click(
            object sender,
            RoutedEventArgs e)
        {
            Frame.Navigate(typeof(LoginPage));
        }

        private async void SignUp_Click(
            object sender,
            RoutedEventArgs e)
        {
            ContentDialog dialog = new ContentDialog
            {
                Title = "Sign Up",
                Content = "Account registration will be implemented later.",
                CloseButtonText = "OK",
                XamlRoot = this.Content.XamlRoot
            };

            await dialog.ShowAsync();
        }
    }
}
