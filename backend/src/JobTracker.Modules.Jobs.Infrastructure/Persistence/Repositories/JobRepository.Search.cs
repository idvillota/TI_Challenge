using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence.Repositories;

internal sealed partial class JobRepository
{
    public async Task<PagedList<Job>> SearchAsync(JobSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Jobs
            .AsNoTracking()
            .Where(job => job.OrganizationId == criteria.OrganizationId);

        if (!string.IsNullOrWhiteSpace(criteria.SearchTerm))
        {
            var term = criteria.SearchTerm.ToLower();
            query = query.Where(job =>
                job.Title.ToLower().Contains(term) ||
                job.Description.ToLower().Contains(term));
        }

        if (criteria.Statuses is { Count: > 0 })
        {
            query = query.Where(job => criteria.Statuses.Contains(job.Status));
        }

        if (criteria.FromDate.HasValue)
        {
            query = query.Where(job => job.ScheduledDate >= criteria.FromDate);
        }

        if (criteria.ToDate.HasValue)
        {
            query = query.Where(job => job.ScheduledDate <= criteria.ToDate);
        }

        if (criteria.AssigneeId.HasValue)
        {
            query = query.Where(job => job.AssigneeId == criteria.AssigneeId);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(job => job.CreatedAt)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<Job>(items, totalCount, criteria.Page, criteria.PageSize);
    }
}
