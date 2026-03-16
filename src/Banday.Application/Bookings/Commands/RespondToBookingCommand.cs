using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Bookings.Commands;

/// <summary>Worker accepts or declines an incoming on-demand booking request.</summary>
public record RespondToBookingCommand(
    Guid BookingId,
    Guid WorkerId,
    bool Accepted
) : IRequest<Result>;

public class RespondToBookingCommandHandler(
    IBookingRepository bookingRepo,
    IWorkerRepository workerRepo,
    IJobNotifier notifier)
    : IRequestHandler<RespondToBookingCommand, Result>
{
    public async Task<Result> Handle(RespondToBookingCommand request, CancellationToken ct)
    {
        var booking = await bookingRepo.GetByIdAsync(request.BookingId, ct);
        if (booking is null)
            return Result.Failure("Booking not found", 404);

        if (booking.Status != BookingStatus.Pending)
            return Result.Failure("Booking is no longer open", 409);

        if (request.Accepted)
        {
            await bookingRepo.AddWorkerAsync(request.BookingId, request.WorkerId, ct);

            // If all slots filled → activate booking
            if (booking.BookingWorkers.Count + 1 >= booking.TotalWorkers)
            {
                await bookingRepo.UpdateStatusAsync(request.BookingId, BookingStatus.Active, ct);
            }
        }

        await notifier.NotifyBookingResponseAsync(
            request.BookingId, request.WorkerId, request.Accepted, ct);

        return Result.Success();
    }
}