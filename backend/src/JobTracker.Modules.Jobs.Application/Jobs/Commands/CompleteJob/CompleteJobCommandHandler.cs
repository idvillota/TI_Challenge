using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Results;
using MediatR;
using Unit = JobTracker.Shared.Results.Unit;

namespace JobTracker.Modules.Jobs.Application.Jobs.Commands.CompleteJob;

internal sealed class CompleteJobCommandHandler(
    IJobRepository jobRepository,
    IUnitOfWork unitOfWork,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<CompleteJobCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(CompleteJobCommand request, CancellationToken cancellationToken)
    {
        var job = await jobRepository.GetByIdAsync(
            request.JobId,
            organizationService.OrganizationId,
            cancellationToken);

        if (job is null)
        {
            return Result.Failure<Unit>(Error.NotFound("Job not found."));
        }

        if (job.Status == JobStatus.Scheduled)
        {
            var startResult = job.Start();
            if (startResult.IsFailure)
            {
                return Result.Failure<Unit>(startResult.Error);
            }
        }

        var completeResult = job.Complete(
            request.SignatureUrl,
            request.PhotoUrls.Select(url => (url, (string?)null)));

        if (completeResult.IsFailure)
        {
            return Result.Failure<Unit>(completeResult.Error);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(Unit.Value);
    }
}
