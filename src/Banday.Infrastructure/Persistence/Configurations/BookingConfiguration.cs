using Banday.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Banday.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.BookingType).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.Category).HasConversion<string>().HasMaxLength(30);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(b => b.PurposeNote).HasMaxLength(500);
        builder.Property(b => b.LocationAddress).HasMaxLength(500);
    }
}

public class BookingWorkerConfiguration : IEntityTypeConfiguration<BookingWorker>
{
    public void Configure(EntityTypeBuilder<BookingWorker> builder)
    {
        builder.HasKey(bw => new { bw.BookingId, bw.WorkerId });

        builder.HasOne(bw => bw.Booking)
            .WithMany(b => b.BookingWorkers)
            .HasForeignKey(bw => bw.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bw => bw.Worker)
            .WithMany(w => w.BookingWorkers)
            .HasForeignKey(bw => bw.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}