using FluentAssertions;
using JobTracker.Modules.Contacts.Application.Contacts.Commands.CreateContact;
using JobTracker.Modules.Contacts.Application.Contacts.Queries.GetContacts;
using JobTracker.Modules.Contacts.Domain.Aggregates;
using JobTracker.Modules.Jobs.Application.Jobs.Commands.CompleteJob;
using JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob;
using JobTracker.Modules.Jobs.Application.Jobs.Queries.SearchJobs;
using JobTracker.Modules.Jobs.Domain.Aggregates;
using NetArchTest.Rules;

namespace JobTracker.Architecture.Tests;

public class ArchitectureTests
{
    [Fact]
    public void CommandHandlers_ShouldBeInternalSealedAndEndWithCommandHandler()
    {
        var result = Types.InAssembly(typeof(CreateJobCommandHandler).Assembly)
            .That()
            .HaveNameEndingWith("CommandHandler")
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void QueryHandlers_ShouldBeInternalSealedAndEndWithQueryHandler()
    {
        var result = Types.InAssembly(typeof(SearchJobsQueryHandler).Assembly)
            .That()
            .HaveNameEndingWith("QueryHandler")
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Commands_ShouldBeSealedAndEndWithCommand()
    {
        var result = Types.InAssembly(typeof(CompleteJobCommand).Assembly)
            .That()
            .HaveNameEndingWith("Command")
            .And()
            .AreNotNested()
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReference_InfrastructureOrApplication()
    {
        var result = Types.InAssembly(typeof(Job).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "JobTracker.Modules.Jobs.Infrastructure",
                "JobTracker.Modules.Jobs.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_ShouldNotReference_Infrastructure()
    {
        var result = Types.InAssembly(typeof(CreateJobCommand).Assembly)
            .ShouldNot()
            .HaveDependencyOn("JobTracker.Modules.Jobs.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ContactsCommandHandlers_ShouldBeInternalSealedAndEndWithCommandHandler()
    {
        var result = Types.InAssembly(typeof(CreateContactCommandHandler).Assembly)
            .That()
            .HaveNameEndingWith("CommandHandler")
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ContactsQueryHandlers_ShouldBeInternalSealedAndEndWithQueryHandler()
    {
        var result = Types.InAssembly(typeof(GetContactsQueryHandler).Assembly)
            .That()
            .HaveNameEndingWith("QueryHandler")
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ContactsDomain_ShouldNotReference_InfrastructureOrApplication()
    {
        var result = Types.InAssembly(typeof(Contact).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "JobTracker.Modules.Contacts.Infrastructure",
                "JobTracker.Modules.Contacts.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ContactsApplication_ShouldNotReference_Infrastructure()
    {
        var result = Types.InAssembly(typeof(CreateContactCommand).Assembly)
            .ShouldNot()
            .HaveDependencyOn("JobTracker.Modules.Contacts.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
