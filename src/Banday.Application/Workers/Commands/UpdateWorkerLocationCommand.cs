using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using MediatR;

namespace Banday.Application.Workers.Commands;

public record UpdateWorkerLocationCommand(
    Guid WorkerId,
    double Lat,
    double Lng,
    Guid? ActiveBookingId  // null if not on a job
) : IRequest<Result>;

public class UpdateWorkerLocationCommandHandler(
    IWorkerRepository workerRepo,
    IJobNotifier notifier)
    : IRequestHandler<UpdateWorkerLocationCommand, Result>
{
    public async Task<Result> Handle(UpdateWorkerLocationCommand request, CancellationToken ct)
    {
        await workerRepo.UpdateLocationAsync(request.WorkerId, request.Lat, request.Lng, ct);

        if (request.ActiveBookingId.HasValue)
        {
            await notifier.BroadcastWorkerLocationAsync(
                request.WorkerId,
                request.ActiveBookingId.Value,
                request.Lat, request.Lng, ct);
        }

        return Result.Success();
    }
}