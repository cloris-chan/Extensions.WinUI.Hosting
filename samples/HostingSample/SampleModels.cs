using Microsoft.UI.Xaml.Data;

namespace Cloris.Extensions.WinUI.Hosting.Sample;

public sealed class SampleSession
{
    public Guid Id { get; } = Guid.NewGuid();

    public DateTimeOffset StartedAt { get; } = DateTimeOffset.Now;
}

public sealed class HomePageModel(SampleSession session)
{
    public string SessionId { get; } = session.Id.ToString("D");

    public string StartedAt { get; } = session.StartedAt.ToString("T");

    public string ActivationMessage { get; } = $"{nameof(HomePage)} was created with a view model, navigation service, and no parameterless constructor.";
}

public sealed class DetailsPageModel(SampleSession session)
{
    public string SessionId { get; } = session.Id.ToString("D");

    public string PageInstanceId { get; } = Guid.NewGuid().ToString("D");

    public string ActivationMessage { get; } = $"{nameof(DetailsPage)} was resolved from the same application service provider through Frame.Navigate(Type).";
}

[Bindable]
public sealed class SessionStatusViewModel(SampleSession session)
{
    public string SessionId { get; } = session.Id.ToString("D");

    public string Status { get; } = $"{nameof(SessionStatusView)} resolved its data context from the application service provider.";
}
