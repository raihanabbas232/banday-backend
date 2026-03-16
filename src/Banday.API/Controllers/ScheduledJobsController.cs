using Banday.Application.ScheduledJobs.Commands;
using Banday.Application.ScheduledJobs.Queries;
using Banday.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Banday.API.Controllers;

[ApiController]
[Route("api/scheduled-jobs")]
[Authorize]
public class ScheduledJobsController(IMediator mediator) : ControllerBase
{
    /// <summary>POST /api/scheduled-jobs — employer posts a scheduled job</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateScheduledJobRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new CreateScheduledJobCommand(
            userId, req.Category, req.SubCategories, req.ScheduledAt,
            req.DurationHours, req.CountNeeded, req.RatePerWorker,
            req.PurposeNote, req.LocationLat, req.LocationLng, req.LocationAddress), ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetNearby), new { }, new { jobId = result.Data })
            : BadRequest(new { error = result.Error });
    }

    /// <summary>GET /api/scheduled-jobs/nearby?lat=&lng=&radius=&category= — worker browses open jobs</summary>
    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearby(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] float radius = 10f,
        [FromQuery] WorkerCategory? category = null,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetOpenJobsNearbyQuery(lat, lng, radius, category), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    /// <summary>GET /api/scheduled-jobs/my-schedule — worker's confirmed jobs</summary>
    [HttpGet("my-schedule")]
    public async Task<IActionResult> GetMySchedule(CancellationToken ct)
    {
        var workerId = GetWorkerId();
        if (workerId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new GetMyScheduleQuery(workerId), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    /// <summary>POST /api/scheduled-jobs/{id}/accept — worker accepts an open slot</summary>
    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, CancellationToken ct)
    {
        var workerId = GetWorkerId();
        if (workerId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new AcceptScheduledJobCommand(id, workerId), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    /// <summary>DELETE /api/scheduled-jobs/{id} — employer cancels their job</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new CancelScheduledJobCommand(id, userId), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    private Guid GetUserId() =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;

    private Guid GetWorkerId() =>
        Guid.TryParse(User.FindFirst("workerId")?.Value, out var id) ? id : Guid.Empty;
}

public record CreateScheduledJobRequest(
    WorkerCategory Category,
    List<string> SubCategories,
    DateTime ScheduledAt,
    int DurationHours,
    int CountNeeded,
    double RatePerWorker,
    string PurposeNote,
    double LocationLat,
    double LocationLng,
    string LocationAddress);
