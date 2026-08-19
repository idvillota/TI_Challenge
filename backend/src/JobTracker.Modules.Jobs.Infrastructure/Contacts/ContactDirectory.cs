using JobTracker.Modules.Contacts.Infrastructure.Persistence;
using JobTracker.Modules.Jobs.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Modules.Jobs.Infrastructure.Contacts;

internal sealed class ContactDirectory(ContactsDbContext contactsDbContext) : IContactDirectory
{
    public async Task<IReadOnlyDictionary<Guid, string>> GetNamesByIdsAsync(
        IReadOnlyCollection<Guid> contactIds,
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        var ids = contactIds.Where(id => id != Guid.Empty).Distinct().ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        return await contactsDbContext.Contacts
            .AsNoTracking()
            .Where(contact => contact.OrganizationId == organizationId && ids.Contains(contact.Id))
            .ToDictionaryAsync(contact => contact.Id, contact => contact.FullName, cancellationToken);
    }
}
