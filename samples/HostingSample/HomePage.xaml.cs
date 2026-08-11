using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

public sealed partial class HomePage : Page
{
    private readonly NavigationService _navigation;

    public HomePageModel ViewModel { get; }

    public HomePage(HomePageModel viewModel, NavigationService navigation)
    {
        ViewModel = viewModel;
        _navigation = navigation;
        InitializeComponent();
    }

    private void OnOpenDetails(object sender, RoutedEventArgs args)
    {
        _navigation.Navigate<DetailsPage>();
    }
}
