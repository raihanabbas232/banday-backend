using Banday.Application.Ratings.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Banday.API.Controllers;

[ApiController]
[Route("api/ratings")]
[Authorize]
public class RatingsController(IMediator mediator) : ControllerBase
{
    /// <summary>POST /api/ratings — submit a review after job completion</summary>
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmitRatingRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(
            new SubmitRatingCommand(req.BookingId, userId, req.RevieweeId, req.Stars, req.Comment), ct);

        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    private Guid GetUserId() =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;
}

public record SubmitRatingRequest(Guid BookingId, Guid RevieweeId, int Stars, string Comment);
