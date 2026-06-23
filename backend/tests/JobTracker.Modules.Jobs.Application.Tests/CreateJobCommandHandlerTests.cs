using FluentAssertions;
using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob;
using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Repositories;
using Moq;

namespace JobTracker.Modules.Jobs.Application.Tests;

public class CreateJobCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistJobAndRaiseDomainEvent()
    {
        var repository = new Mock<IJobRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var organization = new Mock<ICurrentOrganizationService>();
        organization.Setup(x => x.OrganizationId).Returns(Guid.NewGuid());

        Job? capturedJob = null;
        repository.Setup(x => x.AddAsync(It.IsAny<Job>(), It.IsAny<CancellationToken>()))
            .Callback<Job, CancellationToken>((job, _) => capturedJob = job)
            .Returns(Task.CompletedTask);

        var handler = new CreateJobCommandHandler(repository.Object, unitOfWork.Object, organization.Object);
        var command = new CreateJobCommand(
            "Roof repair",
            "Replace shingles",
            "1 Main",
            "Austin",
            "TX",
            "78701",
            Guid.NewGuid(),
            null,
            null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        capturedJob.Should().NotBeNull();
        capturedJob!.DomainEvents.Should().Contain(e => e.GetType().Name == "JobCreatedDomainEvent");
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
