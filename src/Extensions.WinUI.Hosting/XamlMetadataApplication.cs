using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

public abstract partial class XamlMetadataApplication : Application, IXamlMetadataProvider
{
    private IXamlMetadataProvider? _metadataProvider;

    private IXamlMetadataProvider MetadataProvider => _metadataProvider ??= XamlMetadataProviderRegistry.Create();

    public IXamlType? GetXamlType(Type type) => MetadataProvider.GetXamlType(type);

    public IXamlType? GetXamlType(string fullName) => MetadataProvider.GetXamlType(fullName);

    public XmlnsDefinition[] GetXmlnsDefinitions() => MetadataProvider.GetXmlnsDefinitions();
}
