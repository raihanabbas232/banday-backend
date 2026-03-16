using Banday.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Banday.Infrastructure.Persistence.Configurations;

public class ScheduledJobConfiguration : IEntityTypeConfiguration<ScheduledJob>
{
    public void Configure(EntityTypeBuilder<ScheduledJob> builder)
    {
        builder.HasKey(j => j.Id);

        builder.Property(j => j.Category).HasConversion<string>().HasMaxLength(30);
        builder.Property(j => j.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(j => j.PurposeNote).HasMaxLength(500);
        builder.Property(j => j.LocationAddress).HasMaxLength(500);

        builder.Property(j => j.SubCategories)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!)
            .HasColumnType("jsonb");

        builder.HasOne(j => j.Employer)
            .WithMany()
            .HasForeignKey(j => j.EmployerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for geo-filtered open jobs
        builder.HasIndex(j => new { j.Status, j.ScheduledAt });
    }
}

public class ScheduledJobWorkerConfiguration : IEntityTypeConfiguration<ScheduledJobWorker>
{
    public void Configure(EntityTypeBuilder<ScheduledJobWorker> builder)
    {
        builder.HasKey(jw => new { jw.ScheduledJobId, jw.WorkerId });

        builder.HasOne(jw => jw.ScheduledJob)
            .WithMany(j => j.ScheduledJobWorkers)
            .HasForeignKey(jw => jw.ScheduledJobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(jw => jw.Worker)
            .WithMany(w => w.ScheduledJobWorkers)
            .HasForeignKey(jw => jw.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}