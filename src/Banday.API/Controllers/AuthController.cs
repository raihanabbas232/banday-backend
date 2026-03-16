using Banday.Application.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Banday.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// POST /api/auth/verify-otp
    /// Body: { "firebaseIdToken": "..." }
    /// Returns JWT + userId + isNewUser flag
    /// </summary>
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new VerifyOtpCommand(req.FirebaseIdToken), ct);
        if (!result.IsSuccess) return Unauthorized(new { error = result.Error });
        return Ok(result.Data);
    }

    /// <summary>
    /// POST /api/auth/complete-profile
    /// Called after first login to fill in CNIC, name, address, userType.
    /// </summary>
    [HttpPost("complete-profile")]
    public async Task<IActionResult> CompleteProfile([FromBody] CompleteProfileRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var result = await mediator.Send(
            new CompleteProfileCommand(userId, req.FullName, req.Cnic, req.Address, req.UserType), ct);

        return result.IsSuccess ? Ok() : BadRequest(new { error = result.Error });
    }

    private Guid GetUserId() =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;
}

public record VerifyOtpRequest(string FirebaseIdToken);
public record CompleteProfileRequest(
    string FullName, string Cnic, string Address,
    Banday.Domain.Enums.UserType UserType);
