using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence.Repositories;

internal sealed partial class JobRepository(JobsDbContext dbContext) : IJobRepository
{
    public Task<Job?> GetByIdAsync(Guid id, Guid organizationId, CancellationToken cancellationToken = default) =>
        dbContext.Jobs
            .Include("_photos")
            .FirstOrDefaultAsync(job => job.Id == id && job.OrganizationId == organizationId, cancellationToken);
}
