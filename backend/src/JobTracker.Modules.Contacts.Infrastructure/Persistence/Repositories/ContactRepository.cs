using JobTracker.Modules.Contacts.Domain.Aggregates;
using JobTracker.Modules.Contacts.Domain.Repositories;
using JobTracker.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Modules.Contacts.Infrastructure.Persistence.Repositories;

internal sealed class ContactRepository(ContactsDbContext dbContext) : IContactRepository
{
    public async Task AddAsync(Contact contact, CancellationToken cancellationToken = default)
    {
        await dbContext.Contacts.AddAsync(contact, cancellationToken);
    }

    public Task<Contact?> GetByIdAsync(
        Guid id,
        Guid organizationId,
        CancellationToken cancellationToken = default) =>
        dbContext.Contacts.FirstOrDefaultAsync(
            contact => contact.Id == id && contact.OrganizationId == organizationId,
            cancellationToken);

    public async Task<PagedList<ContactListItem>> ListAsync(
        Guid organizationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Contacts
            .AsNoTracking()
            .Where(contact => contact.OrganizationId == organizationId);

        var projected = query
            .OrderBy(contact => contact.FullName)
            .ThenBy(contact => contact.Id)
            .Select(contact => new ContactListItem(
                contact.Id,
                contact.FullName,
                contact.Email,
                contact.Phone,
                contact.IsArchived));

        var totalCount = await projected.CountAsync(cancellationToken);
        var items = await projected
            .Skip((Math.Max(page, 1) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<ContactListItem>(items, totalCount, page, pageSize);
    }
}
