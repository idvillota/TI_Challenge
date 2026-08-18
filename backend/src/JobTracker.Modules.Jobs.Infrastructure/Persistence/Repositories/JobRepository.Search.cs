using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence.Repositories;

internal sealed partial class JobRepository
{
    public async Task<PagedList<JobSearchItem>> SearchAsync(
        JobSearchCriteria criteria,
        CancellationToken cancellationToken = default)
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

        if (criteria.CursorCreatedAt.HasValue && criteria.CursorId.HasValue)
        {
            var cursorDate = criteria.CursorCreatedAt.Value;
            var cursorId = criteria.CursorId.Value;
            query = query.Where(job =>
                job.CreatedAt < cursorDate ||
                (job.CreatedAt == cursorDate && job.Id.CompareTo(cursorId) < 0));
        }

        var projected = query
            .OrderByDescending(job => job.CreatedAt)
            .ThenByDescending(job => job.Id)
            .Select(job => new JobSearchItem(
                job.Id,
                job.Title,
                job.Description,
                job.Status,
                job.Address.Street,
                job.Address.City,
                job.Address.State,
                job.Address.ZipCode,
                job.ScheduledDate,
                job.AssigneeId,
                job.CustomerId,
                job.Photos.Count,
                job.CreatedAt));

        var totalCount = await projected.CountAsync(cancellationToken);

        if (!criteria.CursorCreatedAt.HasValue && criteria.Page > 1)
        {
            projected = projected.Skip((criteria.Page - 1) * criteria.PageSize);
        }

        var items = await projected
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<JobSearchItem>(items, totalCount, criteria.Page, criteria.PageSize);
    }
}
