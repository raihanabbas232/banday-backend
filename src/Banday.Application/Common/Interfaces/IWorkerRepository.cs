using Banday.Domain.Entities;
using Banday.Domain.Enums;

namespace Banday.Application.Common.Interfaces;

public interface IWorkerRepository
{
    Task<Worker?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Worker?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Worker> CreateAsync(Worker worker, CancellationToken ct = default);
    Task<Worker> UpdateAsync(Worker worker, CancellationToken ct = default);

    /// <summary>
    /// Returns available workers within radiusKm of (lat, lng) matching the given category.
    /// Results are sorted by distance ascending.
    /// </summary>
    Task<IEnumerable<(Worker Worker, double DistanceKm)>> GetNearbyAsync(
        double lat, double lng, float radiusKm,
        WorkerCategory category,
        CancellationToken ct = default);

    Task UpdateLocationAsync(Guid workerId, double lat, double lng, CancellationToken ct = default);
    Task SetAvailabilityAsync(Guid workerId, bool isAvailable, CancellationToken ct = default);
}