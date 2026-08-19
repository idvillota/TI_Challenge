using System.Reflection;
using FluentValidation;
using JobTracker.Modules.Contacts.Application.Contacts.Commands.CreateContact;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Modules.Contacts.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddContactsApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(Behaviors.ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssemblyContaining<CreateContactCommandValidator>();

        return services;
    }
}
