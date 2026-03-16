using Banday.Application.Common.Interfaces;
using Banday.Application.Common.Models;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using MediatR;

namespace Banday.Application.Bookings.Queries;

public record BookingHistoryDto(
    Guid Id,
    WorkerCategory Category,
    string PurposeNote,
    double TotalAmount,
    BookingStatus Status,
    DateTime CreatedAt,
    int WorkerCount
);

public record GetBookingHistoryQuery(Guid UserId, UserType UserType) : IRequest<Result<IEnumerable<BookingHistoryDto>>>;

public class GetBookingHistoryQueryHandler(IBookingRepository bookingRepo)
    : IRequestHandler<GetBookingHistoryQuery, Result<IEnumerable<BookingHistoryDto>>>
{
    public async Task<Result<IEnumerable<BookingHistoryDto>>> Handle(GetBookingHistoryQuery request, CancellationToken ct)
    {
        IEnumerable<Booking> bookings = request.UserType == UserType.Client
            ? await bookingRepo.GetByClientIdAsync(request.UserId, ct)
            : await bookingRepo.GetHistoryByWorkerIdAsync(request.UserId, ct);

        var dtos = bookings.Select(b => new BookingHistoryDto(
            b.Id, b.Category, b.PurposeNote, b.TotalAmount,
            b.Status, b.CreatedAt, b.BookingWorkers.Count));

        return Result<IEnumerable<BookingHistoryDto>>.Success(dtos);
    }
}