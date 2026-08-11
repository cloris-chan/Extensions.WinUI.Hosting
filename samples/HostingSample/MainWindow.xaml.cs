using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

public sealed partial class MainWindow : Window
{
    private readonly NavigationService _navigation;
    private string ApplicationTitle => "Extensions.WinUI.Hosting Sample";

    public MainWindow(NavigationService navigation)
    {
        _navigation = navigation;
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TitleBar);
        _navigation.Attach(ContentFrame);
        Navigation.SelectedItem = HomeNavigationItem;
    }

    private void OnNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (ReferenceEquals(args.SelectedItem, HomeNavigationItem))
        {
            _navigation.Navigate<HomePage>();
        }
        else if (ReferenceEquals(args.SelectedItem, DetailsNavigationItem))
        {
            _navigation.Navigate<DetailsPage>();
        }
    }

    private void OnTitleBarBackRequested(TitleBar sender, object args)
    {
        _navigation.GoBack();
    }
}
