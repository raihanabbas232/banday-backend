using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Auth.Commands;

public record CompleteProfileCommand(
    Guid UserId,
    string FullName,
    string Cnic,
    string Address,
    UserType UserType
) : IRequest<Result>;

public class CompleteProfileCommandHandler(IUserRepository userRepo)
    : IRequestHandler<CompleteProfileCommand, Result>
{
    public async Task<Result> Handle(CompleteProfileCommand request, CancellationToken ct)
    {
        var user = await userRepo.GetByIdAsync(request.UserId, ct);
        if (user is null)
            return Result.Failure("User not found", 404);

        user.FullName = request.FullName;
        user.Cnic = request.Cnic;
        user.Address = request.Address;
        user.UserType = request.UserType;
        user.IsVerified = true;

        await userRepo.UpdateAsync(user, ct);
        return Result.Success();
    }
}
