using System.Reflection;
using FluentValidation;
using JobTracker.Modules.Jobs.Application.Jobs.Commands.CreateJob;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Modules.Jobs.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddJobsApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(Behaviors.ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssemblyContaining<CreateJobCommandValidator>();

        return services;
    }
}
