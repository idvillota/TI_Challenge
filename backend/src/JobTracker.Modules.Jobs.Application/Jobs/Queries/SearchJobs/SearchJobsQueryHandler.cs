using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Pagination;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Jobs.Application.Jobs.Queries.SearchJobs;

internal sealed class SearchJobsQueryHandler(
    IJobRepository jobRepository,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<SearchJobsQuery, Result<PagedList<JobResponse>>>
{
    public async Task<Result<PagedList<JobResponse>>> Handle(
        SearchJobsQuery request,
        CancellationToken cancellationToken)
    {
        var criteria = new JobSearchCriteria(
            organizationService.OrganizationId,
            request.SearchTerm,
            request.Statuses,
            request.FromDate,
            request.ToDate,
            request.AssigneeId,
            request.Page,
            request.PageSize,
            request.CursorCreatedAt,
            request.CursorId);

        var jobs = await jobRepository.SearchAsync(criteria, cancellationToken);

        var responses = jobs.Items
            .Select(job => new JobResponse(
                job.Id,
                job.Title,
                job.Description,
                job.Status.ToString(),
                job.Street,
                job.City,
                job.State,
                job.ZipCode,
                job.ScheduledDate,
                job.AssigneeId,
                job.CustomerId,
                job.PhotoCount,
                job.CreatedAt))
            .ToList();

        return Result.Success(new PagedList<JobResponse>(
            responses,
            jobs.TotalCount,
            jobs.Page,
            jobs.PageSize));
    }
}
