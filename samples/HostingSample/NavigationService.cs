using Microsoft.UI.Xaml.Controls;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

public sealed class NavigationService
{
    private Frame? _frame;

    public void Attach(Frame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);

        if (_frame is not null)
        {
            throw new InvalidOperationException("A navigation frame has already been attached.");
        }

        _frame = frame;
    }

    public void Navigate<TPage>() where TPage : Page
    {
        var frame = _frame ?? throw new InvalidOperationException("A navigation frame has not been attached.");
        frame.Navigate(typeof(TPage));
    }

    public void GoBack()
    {
        var frame = _frame ?? throw new InvalidOperationException("A navigation frame has not been attached.");
        if (frame.CanGoBack)
        {
            frame.GoBack();
        }
    }
}
