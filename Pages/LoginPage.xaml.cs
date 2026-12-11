using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AutoCare.Pages
{
    public sealed partial class LoginPage : Page
    {
        public LoginPage()
        {
            this.InitializeComponent();
        }

        private void GoToSignUp_Click(
            object sender,
            RoutedEventArgs e)
        {
            Frame.Navigate(typeof(SignUpPage));
        }

        private async void Login_Click(
            object sender,
            RoutedEventArgs e)
        {

            string email = EmailTextBox.Text;
            ComboBoxItem? sectionItem = SectionComboBox.SelectedValue as ComboBoxItem;
            string section = sectionItem?.Content.ToString() ?? string.Empty;

            string message = $"Email: {email}\nSection: {section}";

            
            switch (section.ToLower())
            {
                case "purchase":
                    Frame.Navigate(typeof(PurchasePage));
                    break;
                case "operation":
                    Frame.Navigate(typeof(OperationPage));
                    break;
                case "adminstration":
                    Frame.Navigate(typeof(AdminstrationPage));
                    break;
            }
        }
    }
}
