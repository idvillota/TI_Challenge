using FluentAssertions;
using NetArchTest.Rules;

namespace JobTracker.Architecture.Tests;

public class ArchitectureTests
{
    [Fact]
    public void CommandHandlers_ShouldBeInternalSealedAndEndWithCommandHandler()
    {
        var result = Types.InAssembly(typeof(JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob.CreateJobCommandHandler).Assembly)
            .That()
            .HaveNameEndingWith("CommandHandler")
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReference_Infrastructure()
    {
        var result = Types.InAssembly(typeof(JobTracker.Modules.Jobs.Domain.Aggregates.Job).Assembly)
            .ShouldNot()
            .HaveDependencyOn("JobTracker.Modules.Jobs.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
