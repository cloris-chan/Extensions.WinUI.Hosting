using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

public static class WinUIApplicationBuilder
{
    static WinUIApplicationBuilder()
    {
        WinRT.ComWrappersSupport.InitializeComWrappers();
    }

    public static WinUIApplicationBuilder<TApplication> Create<TApplication>(Func<IServiceProvider, TApplication> applicationFactory)
        where TApplication : Application, IXamlMetadataProvider
    {
        ArgumentNullException.ThrowIfNull(applicationFactory);
        return new WinUIApplicationBuilder<TApplication>(applicationFactory);
    }

    public static WinUIApplicationBuilder<TApplication> Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TApplication>()
        where TApplication : Application, IXamlMetadataProvider
    {
        return Create(static services => ActivatorUtilities.CreateInstance<TApplication>(services));
    }
}

public sealed class WinUIApplicationBuilder<TApplication> where TApplication : Application, IXamlMetadataProvider
{
    private readonly XamlActivationRegistry _xamlActivations = new();

    private bool _isBuilt;

    internal WinUIApplicationBuilder(Func<IServiceProvider, TApplication> applicationFactory)
    {
        Services.Add(ServiceDescriptor.Singleton(applicationFactory));
    }

    public IServiceCollection Services { get; } = new ServiceCollection();

    public WinUIApplicationBuilder<TApplication> AddView<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView>()
        where TView : FrameworkElement
    {
        ThrowIfBuilt();

        _xamlActivations.Register<TView>();
        Services.AddTransient<TView>();

        return this;
    }

    public WinUIApplicationHost<TApplication> Build()
    {
        ThrowIfBuilt();

        var services = Services.BuildServiceProvider();

        _isBuilt = true;
        return new WinUIApplicationHost<TApplication>(services, _xamlActivations);
    }

    private void ThrowIfBuilt()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException("The application has already been built.");
        }
    }
}
