using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

public static class XamlMetadataProviderRegistry
{
    private static Func<IXamlMetadataProvider>? _factory;
    private static ApplicationRoot? _root;

    public static void Register(Func<IXamlMetadataProvider> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        if (Interlocked.CompareExchange(ref _factory, factory, null) is not null)
        {
            throw new InvalidOperationException("A XAML metadata provider has already been registered.");
        }
    }

    public static IXamlMetadataProvider Create()
    {
        return GetRoot().MetadataProvider;
    }

    internal static object GetRequiredService(Type serviceType)
    {
        ArgumentNullException.ThrowIfNull(serviceType);
        return GetRoot().Services.GetRequiredService(serviceType);
    }

    internal static void InitializeRoot(IServiceProvider services, XamlActivationRegistry xamlActivations)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(xamlActivations);

        var factory = Volatile.Read(ref _factory)
            ?? throw new InvalidOperationException("No XAML metadata provider was registered. Ensure the Extensions.WinUI.Hosting source generator is loaded as an analyzer in the WinUI application project.");
        var metadataProvider = new DependencyInjectionXamlMetadataProvider(services, xamlActivations, factory());
        var root = new ApplicationRoot(services, metadataProvider);

        if (Interlocked.CompareExchange(ref _root, root, null) is not null)
        {
            throw new InvalidOperationException("A WinUI application root has already been initialized in this process.");
        }
    }

    private static ApplicationRoot GetRoot()
    {
        return Volatile.Read(ref _root) ?? throw new InvalidOperationException("The WinUI application root has not been initialized.");
    }

    private sealed class ApplicationRoot(IServiceProvider services, IXamlMetadataProvider metadataProvider)
    {
        public IServiceProvider Services { get; } = services;

        public IXamlMetadataProvider MetadataProvider { get; } = metadataProvider;
    }
}
