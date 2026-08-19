using JobTracker.Modules.Contacts.Application;
using JobTracker.Modules.Contacts.Application.Abstractions;
using JobTracker.Modules.Contacts.Domain.Repositories;
using JobTracker.Modules.Contacts.Infrastructure.Persistence;
using JobTracker.Modules.Contacts.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Modules.Contacts.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddContactsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? "Host=localhost;Port=5432;Database=jobtracker;Username=postgres;Password=postgres";

        services.AddDbContext<ContactsDbContext>(options =>
            options.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<IContactsUnitOfWork, ContactsUnitOfWork>();
        services.AddContactsApplication();

        return services;
    }
}
