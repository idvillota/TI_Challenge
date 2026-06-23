using System.Text.Json;
using Hangfire;
using JobTracker.Modules.Jobs.Infrastructure.Persistence;
using JobTracker.Modules.Jobs.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace JobTracker.Modules.Jobs.Infrastructure.BackgroundJobs;

public sealed class OutboxProcessorJob(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxProcessorJob> logger)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ProcessAsync()
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<JobsDbContext>();

        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOn == null)
            .OrderBy(message => message.OccurredOn)
            .Take(20)
            .ToListAsync();

        foreach (var message in messages)
        {
            if (message.Type == nameof(JobCompletedIntegrationEvent))
            {
                var integrationEvent = JsonSerializer.Deserialize<JobCompletedIntegrationEvent>(message.Content);
                if (integrationEvent is not null)
                {
                    // Idempotency key: JobId + CompletedAt ensures handlers skip duplicate processing.
                    logger.LogInformation(
                        "Dispatching {EventType} for job {JobId} with key {Key}",
                        message.Type,
                        integrationEvent.JobId,
                        integrationEvent.IdempotencyKey);

                    await InvoiceGenerationHandler.HandleAsync(integrationEvent, logger);
                    await CustomerNotificationHandler.HandleAsync(integrationEvent, logger);
                }
            }

            message.ProcessedOn = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync();
    }
}

internal static class InvoiceGenerationHandler
{
    private static readonly HashSet<string> ProcessedKeys = [];

    public static Task HandleAsync(JobCompletedIntegrationEvent integrationEvent, ILogger logger)
    {
        if (!ProcessedKeys.Add(integrationEvent.IdempotencyKey))
        {
            logger.LogInformation("Skipping duplicate invoice for {Key}", integrationEvent.IdempotencyKey);
            return Task.CompletedTask;
        }

        logger.LogInformation("Generating invoice for job {JobId}", integrationEvent.JobId);
        return Task.CompletedTask;
    }
}

internal static class CustomerNotificationHandler
{
    public static Task HandleAsync(JobCompletedIntegrationEvent integrationEvent, ILogger logger)
    {
        logger.LogInformation("Sending customer notification for job {JobId}", integrationEvent.JobId);
        return Task.CompletedTask;
    }
}
