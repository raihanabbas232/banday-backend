using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.ScheduledJobs.Commands;

public record CancelScheduledJobCommand(Guid JobId, Guid EmployerId) : IRequest<Result>;

public class CancelScheduledJobCommandHandler(IScheduledJobRepository repo)
    : IRequestHandler<CancelScheduledJobCommand, Result>
{
    public async Task<Result> Handle(CancelScheduledJobCommand request, CancellationToken ct)
    {
        var job = await repo.GetByIdAsync(request.JobId, ct);
        if (job is null) return Result.Failure("Job not found", 404);
        if (job.EmployerId != request.EmployerId) return Result.Failure("Forbidden", 403);
        if (job.Status == ScheduledJobStatus.Active || job.Status == ScheduledJobStatus.Completed)
            return Result.Failure("Cannot cancel an active or completed job", 409);

        await repo.UpdateStatusAsync(request.JobId, ScheduledJobStatus.Cancelled, ct);
        return Result.Success();
    }
}