using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

[MarkupExtensionReturnType(ReturnType = typeof(object))]
[ContentProperty(Name = nameof(ServiceType))]
public sealed partial class InjectExtension : MarkupExtension
{
    public Type? ServiceType { get; set; }

    protected override object ProvideValue()
    {
        var serviceType = ServiceType
            ?? throw new InvalidOperationException($"{nameof(ServiceType)} must be specified.");

        return XamlMetadataProviderRegistry.GetRequiredService(serviceType);
    }
}
