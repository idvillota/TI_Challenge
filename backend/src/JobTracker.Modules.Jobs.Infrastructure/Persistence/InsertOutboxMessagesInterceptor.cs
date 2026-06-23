using System.Text.Json;
using JobTracker.Modules.Jobs.Domain.Events;
using JobTracker.Modules.Jobs.IntegrationEvents;
using JobTracker.Shared.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence;

public sealed class InsertOutboxMessagesInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is JobsDbContext dbContext)
        {
            var domainEvents = dbContext.ChangeTracker
                .Entries<AggregateRoot<Guid>>()
                .SelectMany(entry => entry.Entity.DomainEvents)
                .ToList();

            foreach (var domainEvent in domainEvents)
            {
                if (domainEvent is JobCompletedDomainEvent completedEvent)
                {
                    var integrationEvent = new JobCompletedIntegrationEvent(
                        completedEvent.JobId,
                        completedEvent.OrganizationId,
                        completedEvent.CustomerId,
                        completedEvent.CompletedAt);

                    dbContext.OutboxMessages.Add(new OutboxMessage
                    {
                        Id = Guid.NewGuid(),
                        Type = nameof(JobCompletedIntegrationEvent),
                        Content = JsonSerializer.Serialize(integrationEvent),
                        OccurredOn = DateTime.UtcNow
                    });
                }
            }

            foreach (var entry in dbContext.ChangeTracker.Entries<AggregateRoot<Guid>>())
            {
                entry.Entity.ClearDomainEvents();
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
