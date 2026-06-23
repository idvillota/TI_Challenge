using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Jobs.Application.Jobs.Commands.CompleteJob;

internal sealed class CompleteJobCommandHandler(
    IJobRepository jobRepository,
    IUnitOfWork unitOfWork,
    ICurrentOrganizationService organizationService)
    : IRequestHandler<CompleteJobCommand, Result>
{
    public async Task<Result> Handle(CompleteJobCommand request, CancellationToken cancellationToken)
    {
        var job = await jobRepository.GetByIdAsync(request.JobId, organizationService.OrganizationId, cancellationToken);

        if (job is null)
        {
            return Result.Failure(Error.NotFound("Job not found."));
        }

        if (job.Status == JobStatus.Scheduled)
        {
            var startResult = job.Start();
            if (startResult.IsFailure)
            {
                return startResult;
            }
        }

        var completeResult = job.Complete(
            request.SignatureUrl,
            request.PhotoUrls.Select(url => (url, (string?)null)));

        if (completeResult.IsFailure)
        {
            return completeResult;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
