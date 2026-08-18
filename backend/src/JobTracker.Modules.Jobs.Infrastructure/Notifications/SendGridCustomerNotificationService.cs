using JobTracker.Modules.Jobs.IntegrationEvents;

namespace JobTracker.Modules.Jobs.Infrastructure.Notifications;

public interface ICustomerNotificationService
{
    Task NotifyJobCompletedAsync(JobCompletedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

/// <summary>
/// SendGrid adapter stub. The Jobs module talks to an interface, not the vendor SDK, so notifications stay replaceable.
/// </summary>
public sealed class SendGridCustomerNotificationService : ICustomerNotificationService
{
    public Task NotifyJobCompletedAsync(
        JobCompletedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        _ = integrationEvent.CustomerId;
        _ = cancellationToken;
        return Task.CompletedTask;
    }
}
