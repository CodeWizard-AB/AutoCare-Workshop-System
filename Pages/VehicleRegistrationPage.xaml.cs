using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AutoCare.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class VehicleRegistrationPage : Page
    {
        public VehicleRegistrationPage()
        {
            InitializeComponent();
        }


        private async void RegisterVehicle_Click(
            object sender,
            RoutedEventArgs e)
        {
            string registration = RegistrationInput.Text;
            string brand = BrandInput.Text;
            string model = ModelInput.Text;
            double year = YearInput.Value;

            ComboBoxItem? selectedItem =
                VehicleTypeComboBox.SelectedItem as ComboBoxItem;

            string vehicleType = selectedItem?.Content?.ToString()
                ?? "Not selected";

            string message =
                $"Registration: {registration}\n" +
                $"Brand: {brand}\n" +
                $"Model: {model}\n" +
                $"Year: {year}\n" +
                $"Type: {vehicleType}";

            ContentDialog dialog = new ContentDialog
            {
                Title = "Vehicle Information",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.Content.XamlRoot
            };

            await dialog.ShowAsync();
        }

    }
}
