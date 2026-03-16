using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.ScheduledJobs.Queries;

public record ScheduledJobDto(
    Guid Id,
    Guid EmployerId,
    string EmployerName,
    WorkerCategory Category,
    List<string> SubCategories,
    DateTime ScheduledAt,
    int DurationHours,
    int CountNeeded,
    int CountConfirmed,
    double RatePerWorker,
    string PurposeNote,
    string LocationAddress,
    ScheduledJobStatus Status,
    double DistanceKm
);

/// <summary>Open jobs a worker can browse and accept near their location.</summary>
public record GetOpenJobsNearbyQuery(
    double Lat, double Lng, float RadiusKm = 10f,
    WorkerCategory? Category = null
) : IRequest<Result<IEnumerable<ScheduledJobDto>>>;

public class GetOpenJobsNearbyQueryHandler(IScheduledJobRepository repo)
    : IRequestHandler<GetOpenJobsNearbyQuery, Result<IEnumerable<ScheduledJobDto>>>
{
    public async Task<Result<IEnumerable<ScheduledJobDto>>> Handle(GetOpenJobsNearbyQuery request, CancellationToken ct)
    {
        var results = await repo.GetOpenNearbyAsync(
            request.Lat, request.Lng, request.RadiusKm, request.Category, ct);

        var dtos = results.Select(r => new ScheduledJobDto(
            r.Job.Id, r.Job.EmployerId,
            r.Job.Employer.FullName,
            r.Job.Category, r.Job.SubCategories,
            r.Job.ScheduledAt, r.Job.DurationHours,
            r.Job.CountNeeded, r.Job.CountConfirmed,
            r.Job.RatePerWorker, r.Job.PurposeNote,
            r.Job.LocationAddress,
            r.Job.Status, r.DistanceKm));

        return Result<IEnumerable<ScheduledJobDto>>.Success(dtos);
    }
}

/// <summary>My confirmed jobs (as worker).</summary>
public record GetMyScheduleQuery(Guid WorkerId) : IRequest<Result<IEnumerable<ScheduledJobDto>>>;

public class GetMyScheduleQueryHandler(IScheduledJobRepository repo)
    : IRequestHandler<GetMyScheduleQuery, Result<IEnumerable<ScheduledJobDto>>>
{
    public async Task<Result<IEnumerable<ScheduledJobDto>>> Handle(GetMyScheduleQuery request, CancellationToken ct)
    {
        var jobs = await repo.GetConfirmedByWorkerIdAsync(request.WorkerId, ct);

        var dtos = jobs.Select(j => new ScheduledJobDto(
            j.Id, j.EmployerId,
            j.Employer.FullName,
            j.Category, j.SubCategories,
            j.ScheduledAt, j.DurationHours,
            j.CountNeeded, j.CountConfirmed,
            j.RatePerWorker, j.PurposeNote,
            j.LocationAddress, j.Status, 0));

        return Result<IEnumerable<ScheduledJobDto>>.Success(dtos);
    }
}