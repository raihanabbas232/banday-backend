using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Ratings.Commands;

public record SubmitRatingCommand(
    Guid BookingId,
    Guid ReviewerId,
    Guid RevieweeId,
    int Stars,
    string Comment
) : IRequest<Result>;

public class SubmitRatingCommandHandler(IRatingRepository ratingRepo, IBookingRepository bookingRepo)
    : IRequestHandler<SubmitRatingCommand, Result>
{
    public async Task<Result> Handle(SubmitRatingCommand request, CancellationToken ct)
    {
        if (request.Stars < 1 || request.Stars > 5)
            return Result.Failure("Stars must be between 1 and 5", 400);

        var booking = await bookingRepo.GetByIdAsync(request.BookingId, ct);
        if (booking is null) return Result.Failure("Booking not found", 404);
        if (booking.Status != BookingStatus.Completed)
            return Result.Failure("Can only rate completed bookings", 409);

        var alreadyRated = await ratingRepo.ExistsForBookingAsync(request.BookingId, request.ReviewerId, ct);
        if (alreadyRated) return Result.Failure("You have already rated this booking", 409);

        var rating = new Rating
        {
            BookingId = request.BookingId,
            ReviewerId = request.ReviewerId,
            RevieweeId = request.RevieweeId,
            Stars = request.Stars,
            Comment = request.Comment
        };

        await ratingRepo.CreateAsync(rating, ct);
        return Result.Success();
    }
}