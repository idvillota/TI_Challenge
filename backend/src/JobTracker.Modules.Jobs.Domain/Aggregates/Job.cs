using JobTracker.Modules.Jobs.Domain.Entities;
using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Modules.Jobs.Domain.Events;
using JobTracker.Modules.Jobs.Domain.ValueObjects;
using JobTracker.Shared.Primitives;
using JobTracker.Shared.Results;

namespace JobTracker.Modules.Jobs.Domain.Aggregates;

public sealed class Job : AggregateRoot<Guid>
{
    private readonly List<JobPhoto> _photos = [];

    private Job(
        Guid id,
        string title,
        string description,
        Address address,
        Guid customerId,
        Guid organizationId)
    {
        Id = id;
        Title = title;
        Description = description;
        Address = address;
        CustomerId = customerId;
        OrganizationId = organizationId;
        Status = JobStatus.Draft;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string Title { get; private set; }
    public string Description { get; private set; }
    public Address Address { get; private set; }
    public JobStatus Status { get; private set; }
    public DateTime? ScheduledDate { get; private set; }
    public Guid? AssigneeId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? SignatureUrl { get; private set; }
    public string? CancellationReason { get; private set; }

    public IReadOnlyCollection<JobPhoto> Photos => _photos.AsReadOnly();

    public static Result<Job> Create(
        string title,
        string description,
        Address address,
        Guid customerId,
        Guid organizationId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return Result.Failure<Job>(Error.Validation("Job title is required."));
        }

        var job = new Job(Guid.NewGuid(), title, description, address, customerId, organizationId);
        job.RaiseDomainEvent(new JobCreatedDomainEvent(job.Id, job.OrganizationId, Guid.Empty, job.Title));
        return Result.Success(job);
    }

    public Result Schedule(DateTime scheduledDate, Guid assigneeId)
    {
        if (Status is JobStatus.Completed or JobStatus.Cancelled)
        {
            return Result.Failure(Error.Conflict("Cannot transition from a terminal state."));
        }

        if (scheduledDate < DateTime.UtcNow)
        {
            return Result.Failure(Error.Validation("A job cannot be scheduled in the past."));
        }

        Status = JobStatus.Scheduled;
        ScheduledDate = scheduledDate;
        AssigneeId = assigneeId;
        UpdatedAt = DateTime.UtcNow;
        RaiseDomainEvent(new JobCreatedDomainEvent(Id, OrganizationId, assigneeId, Title));
        return Result.Success();
    }

    public Result Start()
    {
        if (Status != JobStatus.Scheduled)
        {
            return Result.Failure(Error.Conflict("Only scheduled jobs can move to in progress."));
        }

        Status = JobStatus.InProgress;
        StartedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Complete(string signatureUrl, IEnumerable<(string Url, string? Caption)> photos)
    {
        if (Status is JobStatus.Completed or JobStatus.Cancelled)
        {
            return Result.Failure(Error.Conflict("Cannot transition from a terminal state."));
        }

        if (Status != JobStatus.InProgress && Status != JobStatus.Scheduled)
        {
            return Result.Failure(Error.Conflict("Job must be in progress or scheduled to complete."));
        }

        Status = JobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        SignatureUrl = signatureUrl;
        UpdatedAt = DateTime.UtcNow;

        _photos.Clear();
        foreach (var photo in photos)
        {
            _photos.Add(JobPhoto.Create(photo.Url, DateTime.UtcNow, photo.Caption));
        }

        RaiseDomainEvent(new JobCompletedDomainEvent(Id, OrganizationId, CustomerId, CompletedAt.Value));
        return Result.Success();
    }

    public Result Cancel(string reason)
    {
        if (Status is JobStatus.Completed or JobStatus.Cancelled)
        {
            return Result.Failure(Error.Conflict("Cannot transition from a terminal state."));
        }

        Status = JobStatus.Cancelled;
        CancellationReason = reason;
        UpdatedAt = DateTime.UtcNow;
        RaiseDomainEvent(new JobCancelledDomainEvent(Id, OrganizationId, reason));
        return Result.Success();
    }
}
