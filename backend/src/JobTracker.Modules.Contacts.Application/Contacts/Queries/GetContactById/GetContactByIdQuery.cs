using JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContacts;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContactById;

public sealed record GetContactByIdQuery(Guid Id) : IRequest<Result<ContactResponse>>;
