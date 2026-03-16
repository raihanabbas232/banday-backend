using Banday.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Banday.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(IUserRepository userRepo) : ControllerBase
{
    /// <summary>GET /api/users/me — current user profile</summary>
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();

        var user = await userRepo.GetByIdAsync(userId, ct);
        if (user is null) return NotFound();

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Phone,
            user.Cnic,
            user.Address,
            user.ProfilePhoto,
            UserType = user.UserType.ToString(),
            user.Rating,
            user.TotalReviews,
            user.IsVerified,
            user.CreatedAt
        });
    }

    private Guid GetUserId() =>
        Guid.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;
}
