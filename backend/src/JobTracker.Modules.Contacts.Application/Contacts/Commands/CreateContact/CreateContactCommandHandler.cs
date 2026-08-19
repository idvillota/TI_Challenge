using JobTracker.Modules.Contacts.Application.Abstractions;
using JobTracker.Modules.Contacts.Domain.Aggregates;
using JobTracker.Modules.Contacts.Domain.Repositories;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Contacts.Application.Contacts.Commands.CreateContact;

internal sealed class CreateContactCommandHandler(
    IContactRepository contactRepository,
    IContactsUnitOfWork unitOfWork,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<CreateContactCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateContactCommand request, CancellationToken cancellationToken)
    {
        var contactResult = Contact.Create(
            request.FullName,
            request.Email,
            request.Phone,
            organizationService.OrganizationId);

        if (contactResult.IsFailure)
        {
            return Result.Failure<Guid>(contactResult.Error);
        }

        var contact = contactResult.Value;
        await contactRepository.AddAsync(contact, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(contact.Id);
    }
}
