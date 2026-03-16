using Banday.Application.Common.Interfaces;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Banday.Infrastructure.Persistence.Repositories;

public class ScheduledJobRepository(BandayDbContext db) : IScheduledJobRepository
{
    public Task<ScheduledJob?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.ScheduledJobs
            .Include(j => j.Employer)
            .Include(j => j.ScheduledJobWorkers)
            .FirstOrDefaultAsync(j => j.Id == id, ct);

    public async Task<ScheduledJob> CreateAsync(ScheduledJob job, CancellationToken ct = default)
    {
        db.ScheduledJobs.Add(job);
        await db.SaveChangesAsync(ct);
        return job;
    }

    public async Task<ScheduledJob> UpdateAsync(ScheduledJob job, CancellationToken ct = default)
    {
        db.ScheduledJobs.Update(job);
        await db.SaveChangesAsync(ct);
        return job;
    }

    public async Task<IEnumerable<(ScheduledJob Job, double DistanceKm)>> GetOpenNearbyAsync(
        double lat, double lng, float radiusKm,
        WorkerCategory? category = null,
        CancellationToken ct = default)
    {
        var query = db.ScheduledJobs
            .Include(j => j.Employer)
            .Where(j => j.Status == ScheduledJobStatus.Open);

        if (category.HasValue)
            query = query.Where(j => j.Category == category.Value);

        var jobs = await query.ToListAsync(ct);

        return jobs
            .Select(j => (Job: j, DistanceKm: Haversine(lat, lng, j.LocationLatitude, j.LocationLongitude)))
            .Where(x => x.DistanceKm <= radiusKm)
            .OrderBy(x => x.DistanceKm)
            .ToList();
    }

    public async Task<IEnumerable<ScheduledJob>> GetByEmployerIdAsync(Guid employerId, CancellationToken ct = default) =>
        await db.ScheduledJobs
            .Include(j => j.ScheduledJobWorkers)
            .Where(j => j.EmployerId == employerId)
            .OrderByDescending(j => j.ScheduledAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<ScheduledJob>> GetConfirmedByWorkerIdAsync(Guid workerId, CancellationToken ct = default) =>
        await db.ScheduledJobs
            .Include(j => j.Employer)
            .Where(j => j.ScheduledJobWorkers.Any(jw => jw.WorkerId == workerId)
                     && (j.Status == ScheduledJobStatus.Confirmed || j.Status == ScheduledJobStatus.Upcoming))
            .OrderBy(j => j.ScheduledAt)
            .ToListAsync(ct);

    public async Task<bool> TryAcceptSlotAsync(Guid jobId, Guid workerId, CancellationToken ct = default)
    {
        // Optimistic concurrency: only increment if slots are still available
        var updated = await db.ScheduledJobs
            .Where(j => j.Id == jobId
                     && j.Status == ScheduledJobStatus.Open
                     && j.CountConfirmed < j.CountNeeded)
            .ExecuteUpdateAsync(s => s
                .SetProperty(j => j.CountConfirmed, j => j.CountConfirmed + 1), ct);

        if (updated == 0) return false;

        db.ScheduledJobWorkers.Add(new ScheduledJobWorker
        {
            ScheduledJobId = jobId,
            WorkerId = workerId
        });
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task UpdateStatusAsync(Guid jobId, ScheduledJobStatus status, CancellationToken ct = default)
    {
        await db.ScheduledJobs
            .Where(j => j.Id == jobId)
            .ExecuteUpdateAsync(s => s.SetProperty(j => j.Status, status), ct);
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