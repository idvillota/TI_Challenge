using JobTracker.Shared.Results;
using MediatR;
using Unit = JobTracker.Shared.Results.Unit;

namespace JobTracker.Modules.Jobs.Application.Jobs.Commands.CompleteJob;

public sealed record CompleteJobCommand(
    Guid JobId,
    string SignatureUrl,
    IReadOnlyList<string> PhotoUrls) : IRequest<Result<Unit>>;
