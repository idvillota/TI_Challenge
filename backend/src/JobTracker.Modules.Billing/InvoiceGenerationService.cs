using JobTracker.Modules.Jobs.IntegrationEvents;

namespace JobTracker.Modules.Billing;

/// <summary>
/// Billing bounded context. Consumes Jobs public contracts (OHS) without referencing Jobs.Domain.
/// Idempotency key = JobId + CompletedAt so at-least-once outbox delivery does not create duplicate invoices.
/// </summary>
public interface IInvoiceGenerationService
{
    Task GenerateForCompletedJobAsync(JobCompletedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

public sealed class InvoiceGenerationService : IInvoiceGenerationService
{
    public Task GenerateForCompletedJobAsync(
        JobCompletedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        // Production: persist invoice with UNIQUE(idempotency_key) so retries are no-ops.
        _ = integrationEvent.IdempotencyKey;
        _ = cancellationToken;
        return Task.CompletedTask;
    }
}
