using System.Text.Json;
using Hangfire;
using JobTracker.Modules.Billing;
using JobTracker.Modules.Jobs.Infrastructure.Notifications;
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
        var invoices = scope.ServiceProvider.GetRequiredService<IInvoiceGenerationService>();
        var notifications = scope.ServiceProvider.GetRequiredService<ICustomerNotificationService>();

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
                    var alreadyProcessed = await dbContext.ProcessedMessages
                        .AnyAsync(item => item.IdempotencyKey == integrationEvent.IdempotencyKey);

                    if (alreadyProcessed)
                    {
                        logger.LogInformation("Skipping duplicate dispatch for {Key}", integrationEvent.IdempotencyKey);
                    }
                    else
                    {
                        await invoices.GenerateForCompletedJobAsync(integrationEvent);
                        await notifications.NotifyJobCompletedAsync(integrationEvent);

                        dbContext.ProcessedMessages.Add(new ProcessedMessage
                        {
                            IdempotencyKey = integrationEvent.IdempotencyKey,
                            ProcessedOn = DateTime.UtcNow
                        });
                    }
                }
            }

            message.ProcessedOn = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync();
    }
}
