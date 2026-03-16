using Banday.Application.Common.Interfaces;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Banday.Infrastructure.Persistence.Repositories;

public class WorkerRepository(BandayDbContext db) : IWorkerRepository
{
    public Task<Worker?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Workers.Include(w => w.User).FirstOrDefaultAsync(w => w.Id == id, ct);

    public Task<Worker?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        db.Workers.Include(w => w.User).FirstOrDefaultAsync(w => w.UserId == userId, ct);

    public async Task<Worker> CreateAsync(Worker worker, CancellationToken ct = default)
    {
        db.Workers.Add(worker);
        await db.SaveChangesAsync(ct);
        return worker;
    }

    public async Task<Worker> UpdateAsync(Worker worker, CancellationToken ct = default)
    {
        db.Workers.Update(worker);
        await db.SaveChangesAsync(ct);
        return worker;
    }

    /// <summary>
    /// Haversine distance in SQL using PostgreSQL math functions.
    /// Returns workers within radiusKm, sorted by distance.
    /// </summary>
    public async Task<IEnumerable<(Worker Worker, double DistanceKm)>> GetNearbyAsync(
        double lat, double lng, float radiusKm,
        WorkerCategory category,
        CancellationToken ct = default)
    {
        // Use raw SQL for Haversine since EF Core doesn't have built-in geo
        // For production, consider PostGIS extension for better performance
        const double EarthRadiusKm = 6371.0;

        var workers = await db.Workers
            .Include(w => w.User)
            .Where(w =>
                w.IsAvailable &&
                w.CurrentLatitude.HasValue &&
                w.CurrentLongitude.HasValue &&
                w.Categories.Contains(category))
            .ToListAsync(ct);

        var nearby = workers
            .Select(w => (Worker: w, DistanceKm: Haversine(lat, lng,
                w.CurrentLatitude!.Value, w.CurrentLongitude!.Value)))
            .Where(x => x.DistanceKm <= radiusKm)
            .OrderBy(x => x.DistanceKm)
            .ToList();

        return nearby;
    }

    public async Task UpdateLocationAsync(Guid workerId, double lat, double lng, CancellationToken ct = default)
    {
        await db.Workers
            .Where(w => w.Id == workerId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(w => w.CurrentLatitude, lat)
                .SetProperty(w => w.CurrentLongitude, lng)
                .SetProperty(w => w.LocationUpdatedAt, DateTime.UtcNow), ct);
    }

    public async Task SetAvailabilityAsync(Guid workerId, bool isAvailable, CancellationToken ct = default)
    {
        await db.Workers
            .Where(w => w.Id == workerId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(w => w.IsAvailable, isAvailable), ct);
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = ToRad(lat2 - lat1);
        var dLon = ToRad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}