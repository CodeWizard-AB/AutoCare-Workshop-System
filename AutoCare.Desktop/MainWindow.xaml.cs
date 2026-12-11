using AutoCare.Desktop.Views;
using Microsoft.UI.Xaml;

namespace AutoCare.Desktop
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            AppWindow.SetIcon("Assets/AppIcon.ico");

            // Start on the Login screen
            RootFrame.Navigate(typeof(LoginPage));
        }
    }
}