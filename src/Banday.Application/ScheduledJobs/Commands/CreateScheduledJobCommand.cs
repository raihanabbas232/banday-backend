using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.ScheduledJobs.Commands;

public record CreateScheduledJobCommand(
    Guid EmployerId,
    WorkerCategory Category,
    List<string> SubCategories,
    DateTime ScheduledAt,
    int DurationHours,
    int CountNeeded,
    double RatePerWorker,
    string PurposeNote,
    double LocationLat,
    double LocationLng,
    string LocationAddress
) : IRequest<Result<Guid>>;

public class CreateScheduledJobCommandHandler(IScheduledJobRepository repo)
    : IRequestHandler<CreateScheduledJobCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateScheduledJobCommand request, CancellationToken ct)
    {
        if (request.ScheduledAt <= DateTime.UtcNow.AddMinutes(30))
            return Result<Guid>.Failure("Scheduled time must be at least 30 minutes from now", 400);

        var job = new ScheduledJob
        {
            EmployerId = request.EmployerId,
            Category = request.Category,
            SubCategories = request.SubCategories,
            ScheduledAt = request.ScheduledAt,
            DurationHours = request.DurationHours,
            CountNeeded = request.CountNeeded,
            RatePerWorker = request.RatePerWorker,
            PurposeNote = request.PurposeNote,
            LocationLatitude = request.LocationLat,
            LocationLongitude = request.LocationLng,
            LocationAddress = request.LocationAddress,
        };

        job = await repo.CreateAsync(job, ct);
        return Result<Guid>.Success(job.Id);
    }
}