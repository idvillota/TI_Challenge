using JobTracker.Modules.Jobs.Domain.Repositories;

namespace JobTracker.Modules.Jobs.Application.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICurrentOrganizationService
{
    Guid OrganizationId { get; }
}
