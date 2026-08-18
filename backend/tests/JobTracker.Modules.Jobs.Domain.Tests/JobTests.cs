using FluentAssertions;
using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Events;
using JobTracker.Modules.Jobs.Domain.ValueObjects;

namespace JobTracker.Modules.Jobs.Domain.Tests;

public class JobTests
{
    [Fact]
    public void Schedule_ShouldFail_WhenDateIsInPast()
    {
        var job = CreateJob();
        var result = job.Schedule(DateTime.UtcNow.AddDays(-1), Guid.NewGuid());

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
    }

    [Fact]
    public void Schedule_ShouldNotRaiseJobCreatedEvent()
    {
        var job = CreateJob();
        job.ClearDomainEvents();

        job.Schedule(DateTime.UtcNow.AddDays(1), Guid.NewGuid()).IsSuccess.Should().BeTrue();

        job.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Complete_ShouldFail_WhenJobIsDraft()
    {
        var job = CreateJob();
        var result = job.Complete("signature", []);

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Complete_ShouldFail_WhenJobIsOnlyScheduled()
    {
        var job = CreateJob();
        job.Schedule(DateTime.UtcNow.AddDays(1), Guid.NewGuid());

        var result = job.Complete("signature", []);

        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Contain("in-progress");
    }

    [Fact]
    public void TerminalJob_ShouldRejectFurtherTransitions()
    {
        var job = CreateJob();
        job.Schedule(DateTime.UtcNow.AddDays(1), Guid.NewGuid());
        job.Start();
        job.Complete("signature", [("https://photo", null)]);

        job.Start().IsFailure.Should().BeTrue();
        job.Cancel("too late").IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Complete_ShouldRaiseDomainEvent_WhenTransitionIsValid()
    {
        var job = CreateJob();
        job.Schedule(DateTime.UtcNow.AddDays(1), Guid.NewGuid()).IsSuccess.Should().BeTrue();
        job.Start().IsSuccess.Should().BeTrue();

        var result = job.Complete("signature", [("https://photo", null)]);

        result.IsSuccess.Should().BeTrue();
        job.DomainEvents.Should().ContainSingle(e => e is JobCompletedDomainEvent);
    }

    private static Job CreateJob()
    {
        var address = Address.Create("1 Main", "Austin", "TX", "78701");
        return Job.Create("Roof repair", "Replace shingles", address, Guid.NewGuid(), Guid.NewGuid()).Value;
    }
}

public class AddressTests
{
    [Fact]
    public void Address_ShouldUseStructuralEquality()
    {
        var left = Address.Create("1 Main", "Austin", "TX", "78701", 30.0, -97.0);
        var right = Address.Create("1 Main", "Austin", "TX", "78701", 30.0, -97.0);

        left.Should().Be(right);
        left.Should().NotBeSameAs(right);
    }
}
