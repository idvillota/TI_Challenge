using FluentAssertions;
using JobTracker.Modules.Contacts.Application.Abstractions;
using JobTracker.Modules.Contacts.Application.Contacts.Commands.CreateContact;
using JobTracker.Modules.Contacts.Domain.Aggregates;
using JobTracker.Modules.Contacts.Domain.Repositories;
using Moq;

namespace JobTracker.Modules.Contacts.Application.Tests;

public class CreateContactCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldPersistContactAndReturnId()
    {
        var repository = new Mock<IContactRepository>();
        var unitOfWork = new Mock<IContactsUnitOfWork>();
        var organization = new Mock<ICurrentOrganizationService>();
        var organizationId = Guid.NewGuid();
        organization.Setup(x => x.OrganizationId).Returns(organizationId);

        Contact? captured = null;
        repository.Setup(x => x.AddAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()))
            .Callback<Contact, CancellationToken>((contact, _) => captured = contact)
            .Returns(Task.CompletedTask);

        var handler = new CreateContactCommandHandler(repository.Object, unitOfWork.Object, organization.Object);
        var command = new CreateContactCommand("Dana Reyes", "dana@northl.com", "555-0101");

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        captured.Should().NotBeNull();
        captured!.FullName.Should().Be("Dana Reyes");
        captured.OrganizationId.Should().Be(organizationId);
        captured.IsArchived.Should().BeFalse();
        result.Value.Should().Be(captured.Id);
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenDomainValidationFails()
    {
        var repository = new Mock<IContactRepository>();
        var unitOfWork = new Mock<IContactsUnitOfWork>();
        var organization = new Mock<ICurrentOrganizationService>();
        organization.Setup(x => x.OrganizationId).Returns(Guid.NewGuid());

        var handler = new CreateContactCommandHandler(repository.Object, unitOfWork.Object, organization.Object);
        var command = new CreateContactCommand("Dana Reyes", "not-an-email", "555-0101");

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        repository.Verify(x => x.AddAsync(It.IsAny<Contact>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
