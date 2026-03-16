using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Banday.API.Hubs;

/// <summary>
/// Notifies the employer in real time as workers accept scheduled job slots.
/// Employer joins a group when viewing their posted job.
/// </summary>
[Authorize]
public class ScheduledJobHub : Hub
{
    public async Task SubscribeToJob(string jobId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"scheduledjob-{jobId}");
    }

    public async Task UnsubscribeFromJob(string jobId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"scheduledjob-{jobId}");
    }

    // Server pushes: "SlotFilled" — payload: { CountConfirmed, CountNeeded }
}
