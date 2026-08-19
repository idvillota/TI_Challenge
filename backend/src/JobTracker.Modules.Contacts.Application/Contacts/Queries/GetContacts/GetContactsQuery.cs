using JobTracker.Shared.Pagination;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContacts;

public sealed record GetContactsQuery(
    int Page = 1,
    int PageSize = 20) : IRequest<Result<PagedList<ContactResponse>>>;

public sealed record ContactResponse(
    Guid Id,
    string FullName,
    string Email,
    string Phone,
    bool IsArchived);
