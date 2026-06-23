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
    int PageSize);

public interface IJobRepository
{
    Task<Job?> GetByIdAsync(Guid id, Guid organizationId, CancellationToken cancellationToken = default);
    Task AddAsync(Job job, CancellationToken cancellationToken = default);
    Task<PagedList<Job>> SearchAsync(JobSearchCriteria criteria, CancellationToken cancellationToken = default);
}
