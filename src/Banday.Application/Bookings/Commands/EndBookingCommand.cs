using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Bookings.Commands;

public record EndBookingCommand(Guid BookingId, Guid ClientId) : IRequest<Result>;

public class EndBookingCommandHandler(IBookingRepository bookingRepo, IJobNotifier notifier)
    : IRequestHandler<EndBookingCommand, Result>
{
    public async Task<Result> Handle(EndBookingCommand request, CancellationToken ct)
    {
        var booking = await bookingRepo.GetByIdAsync(request.BookingId, ct);
        if (booking is null) return Result.Failure("Booking not found", 404);
        if (booking.ClientId != request.ClientId) return Result.Failure("Forbidden", 403);

        await bookingRepo.UpdateStatusAsync(request.BookingId, BookingStatus.Completed, ct);
        await notifier.NotifyBookingStatusChangeAsync(request.BookingId.ToString(), "completed", ct);
        return Result.Success();
    }
}