using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Banday.API.Hubs;

/// <summary>
/// Real-time hub for on-demand job broadcasts to nearby workers.
/// Workers join a group named after their workerId on connect.
/// </summary>
[Authorize]
public class JobHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var workerId = Context.UserIdentifier;
        if (workerId is not null)
            await Groups.AddToGroupAsync(Context.ConnectionId, $"worker-{workerId}");

        await base.OnConnectedAsync();
    }

    // Client method: "NewJobRequest" — payload: BookingId, Category, Rate, Distance, PurposeNote
    // Client method: "BookingResponse"  — payload: BookingId, WorkerId, Accepted
    // Client method: "BookingStatusChanged" — payload: BookingId, Status
}
