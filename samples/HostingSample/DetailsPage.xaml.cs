using Microsoft.UI.Xaml.Controls;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

public sealed partial class DetailsPage : Page
{
    public DetailsPageModel ViewModel { get; }

    public DetailsPage(DetailsPageModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
    }
}
