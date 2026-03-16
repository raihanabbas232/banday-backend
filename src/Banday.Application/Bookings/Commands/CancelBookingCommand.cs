using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Bookings.Commands;

public record CancelBookingCommand(Guid BookingId, Guid RequesterId) : IRequest<Result>;

public class CancelBookingCommandHandler(IBookingRepository bookingRepo, IJobNotifier notifier)
    : IRequestHandler<CancelBookingCommand, Result>
{
    public async Task<Result> Handle(CancelBookingCommand request, CancellationToken ct)
    {
        var booking = await bookingRepo.GetByIdAsync(request.BookingId, ct);
        if (booking is null) return Result.Failure("Booking not found", 404);

        // Only client or assigned workers may cancel
        var isClient = booking.ClientId == request.RequesterId;
        var isWorker = booking.BookingWorkers.Any(bw => bw.WorkerId == request.RequesterId);
        if (!isClient && !isWorker) return Result.Failure("Forbidden", 403);

        if (booking.Status == BookingStatus.Completed)
            return Result.Failure("Cannot cancel a completed booking", 409);

        await bookingRepo.UpdateStatusAsync(request.BookingId, BookingStatus.Cancelled, ct);
        await notifier.NotifyBookingStatusChangeAsync(request.BookingId.ToString(), "cancelled", ct);
        return Result.Success();
    }
}