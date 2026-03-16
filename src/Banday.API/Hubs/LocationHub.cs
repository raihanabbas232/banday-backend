using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Banday.API.Hubs;

/// <summary>
/// Workers call SendLocation() while on a job.
/// The client tracking the booking receives WorkerLocationUpdated events.
/// </summary>
[Authorize]
public class LocationHub : Hub
{
    /// <summary>Worker pushes their GPS location. Hub relays to the booking's client group.</summary>
    public async Task SendLocation(string bookingId, double lat, double lng)
    {
        await Clients.Group($"booking-{bookingId}")
            .SendAsync("WorkerLocationUpdated", Context.UserIdentifier, lat, lng);
    }

    /// <summary>Client subscribes to a booking's location stream.</summary>
    public async Task SubscribeToBooking(string bookingId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"booking-{bookingId}");
    }

    public async Task UnsubscribeFromBooking(string bookingId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"booking-{bookingId}");
    }
}
