using JobTracker.Modules.Jobs.Domain.ValueObjects;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob;

public sealed record CreateJobCommand(
    string Title,
    string Description,
    string Street,
    string City,
    string State,
    string ZipCode,
    Guid CustomerId,
    DateTime? ScheduledDate,
    Guid? AssigneeId) : IRequest<Result<Guid>>;
