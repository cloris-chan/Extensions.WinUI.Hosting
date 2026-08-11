using Microsoft.UI.Xaml;

namespace Cloris.Extensions.WinUI.Hosting;

internal sealed class XamlActivationRegistry
{
    private readonly HashSet<Type> _types = [];

    public void Register<TView>() where TView : FrameworkElement
    {
        if (!_types.Add(typeof(TView)))
        {
            throw new InvalidOperationException($"The XAML view '{typeof(TView)}' has already been registered.");
        }
    }

    public bool CanActivate(Type type) => _types.Contains(type);
}
