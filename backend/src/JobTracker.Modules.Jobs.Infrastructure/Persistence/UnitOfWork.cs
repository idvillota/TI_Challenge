using JobTracker.Modules.Jobs.Application.Abstractions;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence;

internal sealed class UnitOfWork(JobsDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
