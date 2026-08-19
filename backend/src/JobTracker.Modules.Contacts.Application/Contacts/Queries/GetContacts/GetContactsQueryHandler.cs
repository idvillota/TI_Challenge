using JobTracker.Modules.Contacts.Application.Abstractions;
using JobTracker.Modules.Contacts.Domain.Repositories;
using JobTracker.Shared.Pagination;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContacts;

internal sealed class GetContactsQueryHandler(
    IContactRepository contactRepository,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<GetContactsQuery, Result<PagedList<ContactResponse>>>
{
    public async Task<Result<PagedList<ContactResponse>>> Handle(
        GetContactsQuery request,
        CancellationToken cancellationToken)
    {
        var contacts = await contactRepository.ListAsync(
            organizationService.OrganizationId,
            request.Page,
            request.PageSize,
            cancellationToken);

        var responses = contacts.Items
            .Select(contact => new ContactResponse(
                contact.Id,
                contact.FullName,
                contact.Email,
                contact.Phone,
                contact.IsArchived))
            .ToList();

        return Result.Success(new PagedList<ContactResponse>(
            responses,
            contacts.TotalCount,
            contacts.Page,
            contacts.PageSize));
    }
}
