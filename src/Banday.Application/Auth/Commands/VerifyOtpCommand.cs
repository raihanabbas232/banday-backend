using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Auth.Commands;

public record VerifyOtpCommand(string FirebaseIdToken) : IRequest<Result<AuthResult>>;

public record AuthResult(string Jwt, Guid UserId, bool IsNewUser);

public class VerifyOtpCommandHandler(IAuthService authService, IUserRepository userRepo)
    : IRequestHandler<VerifyOtpCommand, Result<AuthResult>>
{
    public async Task<Result<AuthResult>> Handle(VerifyOtpCommand request, CancellationToken ct)
    {
        var phone = await authService.VerifyFirebaseTokenAsync(request.FirebaseIdToken, ct);
        if (phone is null)
            return Result<AuthResult>.Failure("Invalid Firebase token", 401);

        var user = await userRepo.GetByPhoneAsync(phone, ct);
        var isNew = user is null;

        if (isNew)
        {
            user = new User { Phone = phone, UserType = UserType.Client };
            user = await userRepo.CreateAsync(user, ct);
        }

        var jwt = authService.GenerateJwt(user!.Id, user.Phone, user.UserType.ToString());
        return Result<AuthResult>.Success(new AuthResult(jwt, user.Id, isNew));
    }
}
