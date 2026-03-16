using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.ScheduledJobs.Commands;

/// <summary>Worker self-selects (accepts) an open scheduled job slot.</summary>
public record AcceptScheduledJobCommand(Guid JobId, Guid WorkerId) : IRequest<Result>;

public class AcceptScheduledJobCommandHandler(
    IScheduledJobRepository repo,
    IJobNotifier notifier)
    : IRequestHandler<AcceptScheduledJobCommand, Result>
{
    public async Task<Result> Handle(AcceptScheduledJobCommand request, CancellationToken ct)
    {
        var job = await repo.GetByIdAsync(request.JobId, ct);
        if (job is null) return Result.Failure("Job not found", 404);
        if (job.Status != ScheduledJobStatus.Open) return Result.Failure("Job is no longer open", 409);

        var accepted = await repo.TryAcceptSlotAsync(request.JobId, request.WorkerId, ct);
        if (!accepted) return Result.Failure("All slots already filled", 409);

        // Re-fetch to get updated counts
        job = await repo.GetByIdAsync(request.JobId, ct);

        // Auto-confirm when all slots are filled
        if (job!.CountConfirmed >= job.CountNeeded)
        {
            await repo.UpdateStatusAsync(request.JobId, ScheduledJobStatus.Confirmed, ct);
        }

        await notifier.NotifyScheduledJobSlotFilledAsync(
            request.JobId, job.CountConfirmed, job.CountNeeded, ct);

        return Result.Success();
    }
}