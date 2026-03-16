using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Bookings.Commands;

public record StartBookingCommand(Guid BookingId, Guid ClientId) : IRequest<Result>;

public class StartBookingCommandHandler(IBookingRepository bookingRepo, IJobNotifier notifier)
    : IRequestHandler<StartBookingCommand, Result>
{
    public async Task<Result> Handle(StartBookingCommand request, CancellationToken ct)
    {
        var booking = await bookingRepo.GetByIdAsync(request.BookingId, ct);
        if (booking is null) return Result.Failure("Booking not found", 404);
        if (booking.ClientId != request.ClientId) return Result.Failure("Forbidden", 403);
        if (booking.Status != BookingStatus.Active) return Result.Failure("Booking not in Active state", 409);

        await bookingRepo.UpdateStatusAsync(request.BookingId, BookingStatus.Active, ct);
        await notifier.NotifyBookingStatusChangeAsync(request.BookingId.ToString(), "started", ct);
        return Result.Success();
    }
}