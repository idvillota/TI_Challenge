using JobTracker.Modules.Jobs.Domain.Aggregates;
using JobTracker.Modules.Jobs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Modules.Jobs.Infrastructure.Persistence;

public sealed class JobsDbContext(DbContextOptions<JobsDbContext> options) : DbContext(options)
{
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("jobs");

        modelBuilder.Entity<Job>(entity =>
        {
            entity.ToTable("jobs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.Property(x => x.SignatureUrl).HasMaxLength(500);
            entity.Property(x => x.CancellationReason).HasMaxLength(500);

            entity.OwnsOne(x => x.Address, address =>
            {
                address.Property(a => a.Street).HasColumnName("street").IsRequired();
                address.Property(a => a.City).HasColumnName("city").IsRequired();
                address.Property(a => a.State).HasColumnName("state").IsRequired();
                address.Property(a => a.ZipCode).HasColumnName("zip_code").IsRequired();
                address.Property(a => a.Latitude).HasColumnName("latitude");
                address.Property(a => a.Longitude).HasColumnName("longitude");
            });

            entity.HasMany<JobPhoto>("Photos")
                .WithOne()
                .HasForeignKey("JobId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation("Photos").HasField("_photos").UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<JobPhoto>(entity =>
        {
            entity.ToTable("job_photos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Url).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Caption).HasMaxLength(500);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("outbox_messages");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Content).HasColumnType("jsonb").IsRequired();
        });
        modelBuilder.Entity<ProcessedMessage>(entity =>
        {
            entity.ToTable("processed_messages");
            entity.HasKey(x => x.IdempotencyKey);
            entity.Property(x => x.IdempotencyKey).HasMaxLength(200);
        });
    }
}

public sealed class OutboxMessage
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime OccurredOn { get; set; }
    public DateTime? ProcessedOn { get; set; }
}

public sealed class ProcessedMessage
{
    public string IdempotencyKey { get; set; } = string.Empty;
    public DateTime ProcessedOn { get; set; }
}
