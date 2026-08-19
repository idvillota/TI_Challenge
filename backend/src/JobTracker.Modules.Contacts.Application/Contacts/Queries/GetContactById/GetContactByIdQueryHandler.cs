using JobTracker.Modules.Contacts.Application.Abstractions;
using JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContacts;
using JobTracker.Modules.Contacts.Domain.Repositories;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContactById;

internal sealed class GetContactByIdQueryHandler(
    IContactRepository contactRepository,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<GetContactByIdQuery, Result<ContactResponse>>
{
    public async Task<Result<ContactResponse>> Handle(
        GetContactByIdQuery request,
        CancellationToken cancellationToken)
    {
        var contact = await contactRepository.GetByIdAsync(
            request.Id,
            organizationService.OrganizationId,
            cancellationToken);

        if (contact is null)
        {
            return Result.Failure<ContactResponse>(Error.NotFound("Contact not found."));
        }

        return Result.Success(new ContactResponse(
            contact.Id,
            contact.FullName,
            contact.Email,
            contact.Phone,
            contact.IsArchived));
    }
}
