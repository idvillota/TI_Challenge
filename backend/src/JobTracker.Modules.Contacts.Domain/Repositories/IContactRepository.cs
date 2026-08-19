using JobTracker.Modules.Contacts.Domain.Aggregates;
using JobTracker.Shared.Pagination;

namespace JobTracker.Modules.Contacts.Domain.Repositories;

public sealed record ContactListItem(
    Guid Id,
    string FullName,
    string Email,
    string Phone,
    bool IsArchived);

public interface IContactRepository
{
    Task AddAsync(Contact contact, CancellationToken cancellationToken = default);
    Task<Contact?> GetByIdAsync(Guid id, Guid organizationId, CancellationToken cancellationToken = default);
    Task<PagedList<ContactListItem>> ListAsync(
        Guid organizationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
