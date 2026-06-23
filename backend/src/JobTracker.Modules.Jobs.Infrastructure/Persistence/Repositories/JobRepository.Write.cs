using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Repositories;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence.Repositories;

internal sealed partial class JobRepository
{
    public async Task AddAsync(Job job, CancellationToken cancellationToken = default)
    {
        await dbContext.Jobs.AddAsync(job, cancellationToken);
    }
}
