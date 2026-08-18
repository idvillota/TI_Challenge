using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Shared.Pagination;

namespace JobTracker.Modules.Jobs.Domain.Repositories;

public sealed record JobSearchCriteria(
    Guid OrganizationId,
    string? SearchTerm,
    IReadOnlyList<JobStatus>? Statuses,
    DateTime? FromDate,
    DateTime? ToDate,
    Guid? AssigneeId,
    int Page,
    int PageSize,
    DateTime? CursorCreatedAt = null,
    Guid? CursorId = null);

public sealed record JobSearchItem(
    Guid Id,
    string Title,
    string Description,
    JobStatus Status,
    string Street,
    string City,
    string State,
    string ZipCode,
    DateTime? ScheduledDate,
    Guid? AssigneeId,
    Guid CustomerId,
    int PhotoCount,
    DateTime CreatedAt);

public interface IJobRepository
{
    Task<Job?> GetByIdAsync(Guid id, Guid organizationId, CancellationToken cancellationToken = default);
    Task AddAsync(Job job, CancellationToken cancellationToken = default);
    Task<PagedList<JobSearchItem>> SearchAsync(JobSearchCriteria criteria, CancellationToken cancellationToken = default);
}
