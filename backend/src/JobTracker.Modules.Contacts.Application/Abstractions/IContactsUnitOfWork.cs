namespace JobTracker.Modules.Contacts.Application.Abstractions;

public interface IContactsUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICurrentOrganizationService
{
    Guid OrganizationId { get; }
}
