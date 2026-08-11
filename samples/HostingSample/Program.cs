using Microsoft.Extensions.DependencyInjection;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

internal static class Program
{
    [STAThread]
    public static void Main()
    {
        var builder = WinUIApplicationBuilder.Create<SampleApplication>();

        builder.Services
            .AddSingleton<MainWindow>()
            .AddSingleton<NavigationService>()
            .AddSingleton<SampleSession>()
            .AddTransient<HomePageModel>()
            .AddTransient<DetailsPageModel>()
            .AddTransient<SessionStatusViewModel>();

        builder
            .AddView<HomePage>()
            .AddView<DetailsPage>()
            .AddView<SessionStatusView>();

        var host = builder.Build();
        _ = host.Services.GetRequiredService<SampleSession>();
        host.Run();
    }
}