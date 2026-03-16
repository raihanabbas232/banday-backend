using Banday.Application.Bookings.Commands;
using Banday.Application.Bookings.Queries;
using Banday.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Banday.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController(IMediator mediator) : ControllerBase
{
    /// <summary>POST /api/bookings — client creates an on-demand booking</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new CreateBookingCommand(
            userId, req.Category, req.TotalWorkers, req.RatePerPerson,
            req.LocationLat, req.LocationLng, req.LocationAddress, req.PurposeNote), ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetHistory), new { }, new { bookingId = result.Data })
            : BadRequest(new { error = result.Error });
    }

    /// <summary>POST /api/bookings/{id}/respond — worker accepts or declines</summary>
    [HttpPost("{id:guid}/respond")]
    public async Task<IActionResult> Respond(Guid id, [FromBody] RespondRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new RespondToBookingCommand(id, userId, req.Accepted), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    /// <summary>POST /api/bookings/{id}/start — client starts the job</summary>
    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(Guid id, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new StartBookingCommand(id, userId), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    /// <summary>POST /api/bookings/{id}/end — client ends the job</summary>
    [HttpPost("{id:guid}/end")]
    public async Task<IActionResult> End(Guid id, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new EndBookingCommand(id, userId), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    /// <summary>POST /api/bookings/{id}/cancel — client or worker cancels (EN_ROUTE only)</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(new CancelBookingCommand(id, userId), ct);
        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    /// <summary>GET /api/bookings/history</summary>
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var userTypeStr = User.FindFirst("userType")?.Value ?? "Client";
        var userType = Enum.Parse<UserType>(userTypeStr);

        var result = await mediator.Send(new GetBookingHistoryQuery(userId, userType), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { error = result.Error });
    }

    private Guid GetUserId() =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;
}

public record CreateBookingRequest(
    WorkerCategory Category,
    int TotalWorkers,
    double RatePerPerson,
    double LocationLat,
    double LocationLng,
    string LocationAddress,
    string PurposeNote);

public record RespondRequest(bool Accepted);
