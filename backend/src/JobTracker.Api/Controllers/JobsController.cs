using JobTracker.Modules.Jobs.Application.Jobs.Commands.CompleteJob;
using JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob;
using JobTracker.Modules.Jobs.Application.Jobs.Queries.SearchJobs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ContactsAbstractions = JobTracker.Modules.Contacts.Application.Abstractions;
using JobsAbstractions = JobTracker.Modules.Jobs.Application.Abstractions;

namespace JobTracker.Api.Services;

public sealed class CurrentOrganizationService(IHttpContextAccessor httpContextAccessor)
    : JobsAbstractions.ICurrentOrganizationService,
      ContactsAbstractions.ICurrentOrganizationService
{
    public Guid OrganizationId
    {
        get
        {
            var header = httpContextAccessor.HttpContext?.Request.Headers["X-Organization-Id"].FirstOrDefault();
            return Guid.TryParse(header, out var organizationId)
                ? organizationId
                : Guid.Parse("11111111-1111-1111-1111-111111111111");
        }
    }
}

[ApiController]
[Route("api/jobs")]
public sealed class JobsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchJobsQuery query, CancellationToken cancellationToken)
    {
        var result = await sender.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? Created($"/api/jobs/{result.Value}", result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteJobRequest request, CancellationToken cancellationToken)
    {
        var command = new CompleteJobCommand(id, request.SignatureUrl, request.PhotoUrls);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

public sealed record CompleteJobRequest(string SignatureUrl, IReadOnlyList<string> PhotoUrls);
