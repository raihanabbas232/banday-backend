using Banday.Domain.Entities;

namespace Banday.Application.Common.Interfaces;

/// <summary>
/// Abstraction over SignalR hubs — pushes real-time events to connected clients.
/// </summary>
public interface IJobNotifier
{
    /// <summary>Broadcasts a new on-demand booking to nearby workers.</summary>
    Task NotifyNearbyWorkersAsync(Booking booking, IEnumerable<Guid> workerIds, CancellationToken ct = default);

    /// <summary>Tells the employer that a worker accepted / declined their booking request.</summary>
    Task NotifyBookingResponseAsync(Guid bookingId, Guid workerId, bool accepted, CancellationToken ct = default);

    /// <summary>Notifies all parties about a booking status change (started, completed, cancelled).</summary>
    Task NotifyBookingStatusChangeAsync(Guid bookingId, string newStatus, CancellationToken ct = default);

    /// <summary>Notifies the employer that a new slot was filled on a scheduled job.</summary>
    Task NotifyScheduledJobSlotFilledAsync(Guid scheduledJobId, int countConfirmed, int countNeeded, CancellationToken ct = default);

    /// <summary>Broadcasts updated worker GPS location to the client tracking that booking.</summary>
    Task BroadcastWorkerLocationAsync(Guid workerId, Guid bookingId, double lat, double lng, CancellationToken ct = default);
}
