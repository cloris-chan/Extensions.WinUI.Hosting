using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

internal sealed partial class DependencyInjectionXamlMetadataProvider(IServiceProvider services, XamlActivationRegistry activations, IXamlMetadataProvider inner) : IXamlMetadataProvider
{
    private readonly Dictionary<Type, IXamlType> _wrappedTypes = [];

    public IXamlType? GetXamlType(Type type) => Wrap(inner.GetXamlType(type));

    public IXamlType? GetXamlType(string fullName) => Wrap(inner.GetXamlType(fullName));

    public XmlnsDefinition[] GetXmlnsDefinitions() => inner.GetXmlnsDefinitions();

    private IXamlType? Wrap(IXamlType? xamlType)
    {
        if (xamlType is null)
        {
            return null;
        }

        var type = xamlType.UnderlyingType;

        if (_wrappedTypes.TryGetValue(type, out var wrapped))
        {
            return wrapped;
        }

        if (!activations.CanActivate(type))
        {
            return xamlType;
        }

        wrapped = new DependencyInjectionXamlType(services, xamlType);
        _wrappedTypes.Add(type, wrapped);
        return wrapped;
    }
}
