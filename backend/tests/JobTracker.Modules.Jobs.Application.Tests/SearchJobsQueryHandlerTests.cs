using FluentAssertions;
using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Application.Jobs.Queries.SearchJobs;
using JobTracker.Modules.Jobs.Domain.Enums;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Shared.Pagination;
using Moq;

namespace JobTracker.Modules.Jobs.Application.Tests;

public class SearchJobsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldIncludeContactName_WhenContactExists()
    {
        var jobId = Guid.NewGuid();
        var contactId = Guid.NewGuid();
        var organizationId = Guid.NewGuid();

        var repository = new Mock<IJobRepository>();
        repository.Setup(x => x.SearchAsync(It.IsAny<JobSearchCriteria>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedList<JobSearchItem>(
                [new JobSearchItem(
                    jobId,
                    "Ridge vent",
                    "",
                    JobStatus.Scheduled,
                    "1 Main",
                    "Austin",
                    "TX",
                    "78701",
                    null,
                    null,
                    contactId,
                    0,
                    DateTime.UtcNow)],
                1,
                1,
                20));

        var directory = new Mock<IContactDirectory>();
        directory.Setup(x => x.GetNamesByIdsAsync(
                It.IsAny<IReadOnlyCollection<Guid>>(),
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, string> { [contactId] = "Dana Reyes" });

        var organization = new Mock<ICurrentOrganizationService>();
        organization.Setup(x => x.OrganizationId).Returns(organizationId);

        var handler = new SearchJobsQueryHandler(repository.Object, directory.Object, organization.Object);
        var result = await handler.Handle(new SearchJobsQuery(null, null, null, null, null), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().ContainSingle();
        result.Value.Items[0].ContactName.Should().Be("Dana Reyes");
    }

    [Fact]
    public async Task Handle_ShouldLeaveContactNameNull_WhenContactIsMissing()
    {
        var contactId = Guid.NewGuid();
        var organizationId = Guid.NewGuid();

        var repository = new Mock<IJobRepository>();
        repository.Setup(x => x.SearchAsync(It.IsAny<JobSearchCriteria>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedList<JobSearchItem>(
                [new JobSearchItem(
                    Guid.NewGuid(),
                    "Gutter repair",
                    "",
                    JobStatus.Draft,
                    "1 Main",
                    "Austin",
                    "TX",
                    "78701",
                    null,
                    null,
                    contactId,
                    0,
                    DateTime.UtcNow)],
                1,
                1,
                20));

        var directory = new Mock<IContactDirectory>();
        directory.Setup(x => x.GetNamesByIdsAsync(
                It.IsAny<IReadOnlyCollection<Guid>>(),
                organizationId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, string>());

        var organization = new Mock<ICurrentOrganizationService>();
        organization.Setup(x => x.OrganizationId).Returns(organizationId);

        var handler = new SearchJobsQueryHandler(repository.Object, directory.Object, organization.Object);
        var result = await handler.Handle(new SearchJobsQuery(null, null, null, null, null), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items[0].ContactName.Should().BeNull();
    }
}
