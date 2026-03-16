using Banday.Application.Common.Interfaces;
using Banday.Domain.Entities;
using Microsoft.AspNetCore.SignalR;

namespace Banday.Infrastructure.Hubs;

/// <summary>
/// IJobNotifier implementation backed by SignalR hubs.
/// Registered in the API project after hub types are available.
/// </summary>
public class SignalRJobNotifier(
    IHubContext<dynamic> jobHub,
    IHubContext<dynamic> locationHub,
    IHubContext<dynamic> scheduledJobHub) : IJobNotifier
{
    public async Task NotifyNearbyWorkersAsync(Booking booking, IEnumerable<Guid> workerIds, CancellationToken ct = default)
    {
        var tasks = workerIds.Select(wId =>
            jobHub.Clients.Group($"worker-{wId}").SendAsync("NewJobRequest", new
            {
                bookingId = booking.Id,
                category = booking.Category.ToString(),
                rate = booking.RatePerPerson,
                workers = booking.TotalWorkers,
                purpose = booking.PurposeNote,
                location = new { booking.LocationLatitude, booking.LocationLongitude, booking.LocationAddress }
            }, ct));

        await Task.WhenAll(tasks);
    }

    public Task NotifyBookingResponseAsync(Guid bookingId, Guid workerId, bool accepted, CancellationToken ct = default) =>
        jobHub.Clients.Group($"booking-{bookingId}").SendAsync("BookingResponse", new
        {
            bookingId, workerId, accepted
        }, ct);

    public Task NotifyBookingStatusChangeAsync(Guid bookingId, string newStatus, CancellationToken ct = default) =>
        jobHub.Clients.Group($"booking-{bookingId}").SendAsync("BookingStatusChanged", new
        {
            bookingId, status = newStatus
        }, ct);

    public Task NotifyScheduledJobSlotFilledAsync(Guid scheduledJobId, int countConfirmed, int countNeeded, CancellationToken ct = default) =>
        scheduledJobHub.Clients.Group($"scheduledjob-{scheduledJobId}").SendAsync("SlotFilled", new
        {
            scheduledJobId, countConfirmed, countNeeded
        }, ct);

    public Task BroadcastWorkerLocationAsync(Guid workerId, Guid bookingId, double lat, double lng, CancellationToken ct = default) =>
        locationHub.Clients.Group($"booking-{bookingId}").SendAsync("WorkerLocationUpdated", new
        {
            workerId, lat, lng
        }, ct);
}
