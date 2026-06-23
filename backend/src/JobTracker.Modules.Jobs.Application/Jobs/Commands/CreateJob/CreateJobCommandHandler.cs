using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Modules.Jobs.Domain.ValueObjects;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob;

internal sealed class CreateJobCommandHandler(
    IJobRepository jobRepository,
    IUnitOfWork unitOfWork,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<CreateJobCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        var address = Address.Create(
            request.Street,
            request.City,
            request.State,
            request.ZipCode);

        var jobResult = Domain.Aggregates.Job.Create(
            request.Title,
            request.Description,
            address,
            request.CustomerId,
            organizationService.OrganizationId);

        if (jobResult.IsFailure)
        {
            return Result.Failure<Guid>(jobResult.Error);
        }

        var job = jobResult.Value;

        if (request.ScheduledDate.HasValue && request.AssigneeId.HasValue)
        {
            var scheduleResult = job.Schedule(request.ScheduledDate.Value, request.AssigneeId.Value);
            if (scheduleResult.IsFailure)
            {
                return Result.Failure<Guid>(scheduleResult.Error);
            }
        }

        await jobRepository.AddAsync(job, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(job.Id);
    }
}
