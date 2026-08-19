using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Shared.Pagination;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Jobs.Application.Jobs.Queries.SearchJobs;

public sealed record SearchJobsQuery(
    string? SearchTerm,
    IReadOnlyList<JobStatus>? Statuses,
    DateTime? FromDate,
    DateTime? ToDate,
    Guid? AssigneeId,
    int Page = 1,
    int PageSize = 20,
    DateTime? CursorCreatedAt = null,
    Guid? CursorId = null) : IRequest<Result<PagedList<JobResponse>>>;

public sealed record JobResponse(
    Guid Id,
    string Title,
    string Description,
    string Status,
    string Street,
    string City,
    string State,
    string ZipCode,
    DateTime? ScheduledDate,
    Guid? AssigneeId,
    Guid CustomerId,
    string? ContactName,
    int PhotoCount,
    DateTime CreatedAt);
