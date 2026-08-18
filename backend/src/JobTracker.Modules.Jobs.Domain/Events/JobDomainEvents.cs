using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Shared.Primitives;

namespace JobTracker.Modules.Jobs.Domain.Events;

public sealed record JobCreatedDomainEvent(
    Guid JobId,
    Guid OrganizationId,
    Guid? AssigneeId,
    string Title) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record JobCompletedDomainEvent(
    Guid JobId,
    Guid OrganizationId,
    Guid CustomerId,
    DateTime CompletedAt) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record JobCancelledDomainEvent(
    Guid JobId,
    Guid OrganizationId,
    string Reason) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
