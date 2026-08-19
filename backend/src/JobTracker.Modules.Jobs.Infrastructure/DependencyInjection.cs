using Hangfire;
using Hangfire.PostgreSql;
using JobTracker.Modules.Billing;
using JobTracker.Modules.Jobs.Application;
using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Domain.Repositories;
using JobTracker.Modules.Jobs.Infrastructure.BackgroundJobs;
using JobTracker.Modules.Jobs.Infrastructure.Contacts;
using JobTracker.Modules.Jobs.Infrastructure.Notifications;
using JobTracker.Modules.Jobs.Infrastructure.Persistence;
using JobTracker.Modules.Jobs.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Modules.Jobs.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddJobsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? "Host=localhost;Port=5432;Database=jobtracker;Username=postgres;Password=postgres";

        services.AddScoped<InsertOutboxMessagesInterceptor>();
        services.AddDbContext<JobsDbContext>((serviceProvider, options) =>
            options.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(serviceProvider.GetRequiredService<InsertOutboxMessagesInterceptor>()));

        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IContactDirectory, ContactDirectory>();
        services.AddScoped<OutboxProcessorJob>();
        services.AddScoped<IInvoiceGenerationService, InvoiceGenerationService>();
        services.AddScoped<ICustomerNotificationService, SendGridCustomerNotificationService>();

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));

        services.AddHangfireServer();
        services.AddJobsApplication();

        return services;
    }

    public static void UseJobsInfrastructure(this IApplicationBuilder app)
    {
        RecurringJob.AddOrUpdate<OutboxProcessorJob>(
            "process-outbox",
            job => job.ProcessAsync(),
            Cron.Minutely);
    }
}
