using Banday.Domain.Entities;
using Banday.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Banday.Infrastructure.Persistence;

public class BandayDbContext(DbContextOptions<BandayDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Worker> Workers => Set<Worker>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingWorker> BookingWorkers => Set<BookingWorker>();
    public DbSet<ScheduledJob> ScheduledJobs => Set<ScheduledJob>();
    public DbSet<ScheduledJobWorker> ScheduledJobWorkers => Set<ScheduledJobWorker>();
    public DbSet<Rating> Ratings => Set<Rating>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BandayDbContext).Assembly);
    }
}