using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Workers.Queries;

public record NearbyWorkerDto(
    Guid WorkerId,
    Guid UserId,
    string FullName,
    string? ProfilePhoto,
    float Rating,
    int TotalReviews,
    WorkerCategory[] Categories,
    double RatePerHour,
    double DistanceKm,
    bool IsAvailable
);

public record GetNearbyWorkersQuery(
    double Lat,
    double Lng,
    float RadiusKm,
    WorkerCategory Category
) : IRequest<Result<IEnumerable<NearbyWorkerDto>>>;

public class GetNearbyWorkersQueryHandler(IWorkerRepository workerRepo)
    : IRequestHandler<GetNearbyWorkersQuery, Result<IEnumerable<NearbyWorkerDto>>>
{
    public async Task<Result<IEnumerable<NearbyWorkerDto>>> Handle(GetNearbyWorkersQuery request, CancellationToken ct)
    {
        var results = await workerRepo.GetNearbyAsync(
            request.Lat, request.Lng, request.RadiusKm, request.Category, ct);

        var dtos = results.Select(r => new NearbyWorkerDto(
            WorkerId: r.Worker.Id,
            UserId: r.Worker.UserId,
            FullName: r.Worker.User.FullName,
            ProfilePhoto: r.Worker.User.ProfilePhoto,
            Rating: r.Worker.User.Rating,
            TotalReviews: r.Worker.User.TotalReviews,
            Categories: r.Worker.Categories.ToArray(),
            RatePerHour: r.Worker.CategoryRates.TryGetValue(request.Category, out var rate) ? rate : 0,
            DistanceKm: r.DistanceKm,
            IsAvailable: r.Worker.IsAvailable
        ));

        return Result<IEnumerable<NearbyWorkerDto>>.Success(dtos);
    }
}
