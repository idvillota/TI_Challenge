using FluentAssertions;
using JobTracker.Modules.Contacts.Domain.Aggregates;

namespace JobTracker.Modules.Contacts.Domain.Tests;

public class ContactTests
{
    private static readonly Guid OrganizationId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public void Create_ShouldSucceed_WhenDataIsValid()
    {
        var result = Contact.Create("Dana Reyes", "dana@northl.com", "555-0101", OrganizationId);

        result.IsSuccess.Should().BeTrue();
        result.Value.FullName.Should().Be("Dana Reyes");
        result.Value.Email.Should().Be("dana@northl.com");
        result.Value.Phone.Should().Be("555-0101");
        result.Value.OrganizationId.Should().Be(OrganizationId);
        result.Value.IsArchived.Should().BeFalse();
    }

    [Fact]
    public void Create_ShouldFail_WhenFullNameIsMissing()
    {
        var result = Contact.Create(" ", "dana@northl.com", "555-0101", OrganizationId);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Validation");
        result.Error.Message.Should().Contain("Full name");
    }

    [Fact]
    public void Create_ShouldFail_WhenEmailIsInvalid()
    {
        var result = Contact.Create("Dana Reyes", "not-an-email", "555-0101", OrganizationId);

        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Contain("email");
    }

    [Fact]
    public void Create_ShouldFail_WhenPhoneIsMissing()
    {
        var result = Contact.Create("Dana Reyes", "dana@northl.com", " ", OrganizationId);

        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Contain("Phone");
    }

    [Fact]
    public void Create_ShouldFail_WhenOrganizationIdIsEmpty()
    {
        var result = Contact.Create("Dana Reyes", "dana@northl.com", "555-0101", Guid.Empty);

        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Contain("Organization");
    }
}
