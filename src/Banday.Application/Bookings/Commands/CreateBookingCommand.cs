using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Bookings.Commands;

public record CreateBookingCommand(
    Guid ClientId,
    WorkerCategory Category,
    int TotalWorkers,
    double RatePerPerson,
    double LocationLat,
    double LocationLng,
    string LocationAddress,
    string PurposeNote
) : IRequest<Result<Guid>>;

public class CreateBookingCommandHandler(
    IBookingRepository bookingRepo,
    IWorkerRepository workerRepo,
    IJobNotifier notifier)
    : IRequestHandler<CreateBookingCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateBookingCommand request, CancellationToken ct)
    {
        var booking = new Booking
        {
            ClientId = request.ClientId,
            BookingType = request.TotalWorkers > 1 ? BookingType.Bulk : BookingType.Individual,
            Category = request.Category,
            TotalWorkers = request.TotalWorkers,
            RatePerPerson = request.RatePerPerson,
            TotalAmount = request.RatePerPerson * request.TotalWorkers,
            LocationLatitude = request.LocationLat,
            LocationLongitude = request.LocationLng,
            LocationAddress = request.LocationAddress,
            PurposeNote = request.PurposeNote,
            Status = BookingStatus.Pending
        };

        booking = await bookingRepo.CreateAsync(booking, ct);

        // Find nearby available workers and push live request via SignalR
        var nearby = await workerRepo.GetNearbyAsync(
            request.LocationLat, request.LocationLng,
            radiusKm: 10f, request.Category, ct);

        var workerIds = nearby.Select(n => n.Worker.Id).Take(50);
        await notifier.NotifyNearbyWorkersAsync(booking, workerIds, ct);

        return Result<Guid>.Success(booking.Id);
    }
}