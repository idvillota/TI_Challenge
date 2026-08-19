using Hangfire;
using JobTracker.Api.Services;
using JobTracker.Modules.Contacts.Infrastructure;
using JobTracker.Modules.Contacts.Infrastructure.Persistence;
using JobTracker.Modules.Jobs.Infrastructure;
using JobTracker.Modules.Jobs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ContactsAbstractions = JobTracker.Modules.Contacts.Application.Abstractions;
using JobsAbstractions = JobTracker.Modules.Jobs.Application.Abstractions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentOrganizationService>();
builder.Services.AddScoped<JobsAbstractions.ICurrentOrganizationService>(
    services => services.GetRequiredService<CurrentOrganizationService>());
builder.Services.AddScoped<ContactsAbstractions.ICurrentOrganizationService>(
    services => services.GetRequiredService<CurrentOrganizationService>());
builder.Services.AddJobsInfrastructure(builder.Configuration);
builder.Services.AddContactsInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var jobsDbContext = scope.ServiceProvider.GetRequiredService<JobsDbContext>();
    await jobsDbContext.Database.EnsureCreatedAsync();

    var contactsDbContext = scope.ServiceProvider.GetRequiredService<ContactsDbContext>();
    await contactsDbContext.Database.EnsureCreatedAsync();
    await contactsDbContext.Database.ExecuteSqlRawAsync(
        """
        CREATE SCHEMA IF NOT EXISTS contacts;
        CREATE TABLE IF NOT EXISTS contacts.contacts (
            id UUID PRIMARY KEY,
            organization_id UUID NOT NULL,
            full_name TEXT NOT NULL,
            email TEXT NOT NULL,
            phone TEXT NOT NULL,
            is_archived BOOLEAN NOT NULL DEFAULT FALSE
        );
        CREATE INDEX IF NOT EXISTS idx_contacts_org ON contacts.contacts (organization_id);
        """);
}

app.UseCors();
app.UseHangfireDashboard("/hangfire");
app.MapControllers();
app.UseJobsInfrastructure();

app.Run();

public partial class Program;
