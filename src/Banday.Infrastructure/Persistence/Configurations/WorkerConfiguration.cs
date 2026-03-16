using Banday.Domain.Entities;
using Banday.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Banday.Infrastructure.Persistence.Configurations;

public class WorkerConfiguration : IEntityTypeConfiguration<Worker>
{
    public void Configure(EntityTypeBuilder<Worker> builder)
    {
        builder.HasKey(w => w.Id);

        // Store List<WorkerCategory> as JSON array in a single column
        builder.Property(w => w.Categories)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<WorkerCategory>>(v, (JsonSerializerOptions?)null)!)
            .HasColumnType("jsonb");

        builder.Property(w => w.SubCategories)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!)
            .HasColumnType("jsonb");

        builder.Property(w => w.CategoryRates)
            .HasConversion(
                v => JsonSerializer.Serialize(v.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value), (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, double>>(v, (JsonSerializerOptions?)null)!
                    .ToDictionary(kv => Enum.Parse<WorkerCategory>(kv.Key), kv => kv.Value))
            .HasColumnType("jsonb");

        builder.Property(w => w.Certifications)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!)
            .HasColumnType("jsonb");

        builder.Property(w => w.Skills)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null)!)
            .HasColumnType("jsonb");

        builder.Property(w => w.Bio).HasMaxLength(1000);
    }
}