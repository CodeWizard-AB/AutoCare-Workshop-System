using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace AutoCare.Desktop;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is string sectionName)
        {
            this.Content = new TextBlock
            {
                Text = $"{sectionName} Module — Ready to Build",
                FontSize = 24,
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
            };
        }
    }
}