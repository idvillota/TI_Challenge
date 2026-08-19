using JobTracker.Modules.Contacts.Application.Abstractions;

namespace JobTracker.Modules.Contacts.Infrastructure.Persistence;

internal sealed class ContactsUnitOfWork(ContactsDbContext dbContext) : IContactsUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
