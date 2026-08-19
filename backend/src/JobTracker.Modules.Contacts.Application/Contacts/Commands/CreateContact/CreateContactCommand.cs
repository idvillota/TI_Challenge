using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Contacts.Application.Contacts.Commands.CreateContact;

public sealed record CreateContactCommand(
    string FullName,
    string Email,
    string Phone) : IRequest<Result<Guid>>;
