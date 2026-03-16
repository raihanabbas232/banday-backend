using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using MediatR;

namespace Banday.Application.Workers.Commands;

public record ToggleAvailabilityCommand(Guid WorkerId, bool IsAvailable) : IRequest<Result>;

public class ToggleAvailabilityCommandHandler(IWorkerRepository workerRepo)
    : IRequestHandler<ToggleAvailabilityCommand, Result>
{
    public async Task<Result> Handle(ToggleAvailabilityCommand request, CancellationToken ct)
    {
        await workerRepo.SetAvailabilityAsync(request.WorkerId, request.IsAvailable, ct);
        return Result.Success();
    }
}