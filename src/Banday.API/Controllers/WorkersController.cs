using Banday.Application.Workers.Commands;
using Banday.Application.Workers.Queries;
using Banday.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Banday.API.Controllers;

[ApiController]
[Route("api/workers")]
[Authorize]
public class WorkersController(IMediator mediator) : ControllerBase
{
    /// <summary>GET /api/workers/nearby?lat=&lng=&radius=&category= </summary>
    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearby(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] float radius = 10f,
        [FromQuery] WorkerCategory category = WorkerCategory.Banda,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetNearbyWorkersQuery(lat, lng, radius, category), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    /// <summary>POST /api/workers/location — worker sends GPS ping</summary>
    [HttpPost("location")]
    public async Task<IActionResult> UpdateLocation([FromBody] UpdateLocationRequest req, CancellationToken ct)
    {
        var workerId = GetWorkerId();
        if (workerId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(
            new UpdateWorkerLocationCommand(workerId, req.Lat, req.Lng, req.ActiveBookingId), ct);

        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    /// <summary>PATCH /api/workers/availability</summary>
    [HttpPatch("availability")]
    public async Task<IActionResult> SetAvailability([FromBody] SetAvailabilityRequest req, CancellationToken ct)
    {
        var workerId = GetWorkerId();
        if (workerId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new ToggleAvailabilityCommand(workerId, req.IsAvailable), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    private Guid GetWorkerId() =>
        Guid.TryParse(User.FindFirst("workerId")?.Value, out var id) ? id : Guid.Empty;
}

public record UpdateLocationRequest(double Lat, double Lng, Guid? ActiveBookingId);
public record SetAvailabilityRequest(bool IsAvailable);
