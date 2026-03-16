using Banday.Domain.Entities;
using Banday.Domain.Enums;

namespace Banday.Application.Common.Interfaces;

public interface IScheduledJobRepository
{
    Task<ScheduledJob?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ScheduledJob> CreateAsync(ScheduledJob job, CancellationToken ct = default);
    Task<ScheduledJob> UpdateAsync(ScheduledJob job, CancellationToken ct = default);

    /// <summary>Returns open jobs matching category, near the given coordinates.</summary>
    Task<IEnumerable<(ScheduledJob Job, double DistanceKm)>> GetOpenNearbyAsync(
        double lat, double lng, float radiusKm,
        WorkerCategory? category = null,
        CancellationToken ct = default);

    Task<IEnumerable<ScheduledJob>> GetByEmployerIdAsync(Guid employerId, CancellationToken ct = default);
    Task<IEnumerable<ScheduledJob>> GetConfirmedByWorkerIdAsync(Guid workerId, CancellationToken ct = default);

    /// <summary>Atomically increments CountConfirmed and adds worker. Returns false if already full.</summary>
    Task<bool> TryAcceptSlotAsync(Guid jobId, Guid workerId, CancellationToken ct = default);

    Task UpdateStatusAsync(Guid jobId, ScheduledJobStatus status, CancellationToken ct = default);
}