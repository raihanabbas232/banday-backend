using Banday.Domain.Entities;
using Banday.Domain.Enums;

namespace Banday.Application.Common.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Booking> CreateAsync(Booking booking, CancellationToken ct = default);
    Task<Booking> UpdateAsync(Booking booking, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetByClientIdAsync(Guid clientId, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetActiveByWorkerIdAsync(Guid workerId, CancellationToken ct = default);
    Task<IEnumerable<Booking>> GetHistoryByWorkerIdAsync(Guid workerId, CancellationToken ct = default);
    Task AddWorkerAsync(Guid bookingId, Guid workerId, CancellationToken ct = default);
    Task MarkWorkerArrivedAsync(Guid bookingId, Guid workerId, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid bookingId, BookingStatus status, CancellationToken ct = default);
}