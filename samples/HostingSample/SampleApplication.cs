using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

public sealed partial class SampleApplication(IServiceProvider services) : Application, IXamlMetadataProvider
{
    public MainWindow MainWindow { get => field ??= services.GetRequiredService<MainWindow>(); }

    public IXamlType? GetXamlType(Type type) => XamlMetadataProviderRegistry.Create().GetXamlType(type);

    public IXamlType? GetXamlType(string fullName) => XamlMetadataProviderRegistry.Create().GetXamlType(fullName);

    public XmlnsDefinition[] GetXmlnsDefinitions() => XamlMetadataProviderRegistry.Create().GetXmlnsDefinitions();

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Resources.MergedDictionaries.Add(new XamlControlsResources());
        Resources.MergedDictionaries.Add(new SampleResources());
        MainWindow.Activate();
    }
}
