using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

public sealed partial class WinUIApplicationHost<TApplication> : IDisposable
    where TApplication : Application, IXamlMetadataProvider
{
    private readonly Lock _stateGate = new();
    private readonly ServiceProvider _services;
    private readonly XamlActivationRegistry _xamlActivations;

    private bool _hasRun;
    private bool _isDisposed;

    internal WinUIApplicationHost(ServiceProvider services, XamlActivationRegistry xamlActivations)
    {
        _services = services;
        _xamlActivations = xamlActivations;
    }

    public IServiceProvider Services
    {
        get
        {
            lock (_stateGate)
            {
                ObjectDisposedException.ThrowIf(_isDisposed, this);
                if (_hasRun)
                {
                    throw new InvalidOperationException("The application services can only be accessed before the application runs.");
                }

                return _services;
            }
        }
    }

    public void Run()
    {
        lock (_stateGate)
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);
            if (_hasRun)
            {
                throw new InvalidOperationException("The application has already run.");
            }

            _hasRun = true;
        }

        try
        {
            Application.Start(_ =>
            {
                var dispatcherQueue = DispatcherQueue.GetForCurrentThread();
                SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(dispatcherQueue));

                XamlMetadataProviderRegistry.InitializeRoot(_services, _xamlActivations);
                _services.GetRequiredService<TApplication>();
            });
        }
        finally
        {
            try
            {
                _services.Dispose();
            }
            finally
            {
                lock (_stateGate)
                {
                    _isDisposed = true;
                }
            }
        }
    }

    public void Dispose()
    {
        lock (_stateGate)
        {
            if (_isDisposed)
            {
                return;
            }

            if (_hasRun)
            {
                throw new InvalidOperationException("The application cannot be disposed while it is running.");
            }

            _isDisposed = true;
        }

        _services.Dispose();
    }
}
