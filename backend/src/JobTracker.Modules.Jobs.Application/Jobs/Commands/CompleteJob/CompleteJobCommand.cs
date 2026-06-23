using JobTracker.Shared.Results;
using MediatR;

namespace JobTracker.Modules.Jobs.Application.Jobs.Commands.CompleteJob;

public sealed record CompleteJobCommand(
    Guid JobId,
    string SignatureUrl,
    IReadOnlyList<string> PhotoUrls) : IRequest<Result>;
