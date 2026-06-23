namespace JobTracker.Modules.Jobs.IntegrationEvents;

public sealed record JobCompletedIntegrationEvent(
    Guid JobId,
    Guid OrganizationId,
    Guid CustomerId,
    DateTime CompletedAt)
{
    public string IdempotencyKey => $"{JobId}:{CompletedAt:O}";
}
