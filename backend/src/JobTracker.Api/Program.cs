using Hangfire;
using JobTracker.Api.Services;
using JobTracker.Modules.Jobs.Application.Abstractions;
using JobTracker.Modules.Jobs.Infrastructure;
using JobTracker.Modules.Jobs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentOrganizationService, CurrentOrganizationService>();
builder.Services.AddJobsInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<JobsDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseCors();
app.UseHangfireDashboard("/hangfire");
app.MapControllers();
app.UseJobsInfrastructure();

app.Run();

public partial class Program;
