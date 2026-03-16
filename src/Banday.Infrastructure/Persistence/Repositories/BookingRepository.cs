using Banday.Application.Common.Interfaces;
using Banday.Domain.Entities;
using Banday.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Banday.Infrastructure.Persistence.Repositories;

public class BookingRepository(BandayDbContext db) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Bookings
            .Include(b => b.BookingWorkers)
                .ThenInclude(bw => bw.Worker).ThenInclude(w => w.User)
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<Booking> CreateAsync(Booking booking, CancellationToken ct = default)
    {
        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);
        return booking;
    }

    public async Task<Booking> UpdateAsync(Booking booking, CancellationToken ct = default)
    {
        db.Bookings.Update(booking);
        await db.SaveChangesAsync(ct);
        return booking;
    }

    public Task<IEnumerable<Booking>> GetByClientIdAsync(Guid clientId, CancellationToken ct = default) =>
        Task.FromResult<IEnumerable<Booking>>(
            db.Bookings
                .Include(b => b.BookingWorkers)
                .Where(b => b.ClientId == clientId)
                .OrderByDescending(b => b.CreatedAt)
                .AsEnumerable());

    public Task<IEnumerable<Booking>> GetActiveByWorkerIdAsync(Guid workerId, CancellationToken ct = default) =>
        Task.FromResult<IEnumerable<Booking>>(
            db.Bookings
                .Include(b => b.BookingWorkers)
                .Include(b => b.Client)
                .Where(b => b.BookingWorkers.Any(bw => bw.WorkerId == workerId)
                         && b.Status == BookingStatus.Active)
                .AsEnumerable());

    public Task<IEnumerable<Booking>> GetHistoryByWorkerIdAsync(Guid workerId, CancellationToken ct = default) =>
        Task.FromResult<IEnumerable<Booking>>(
            db.Bookings
                .Include(b => b.BookingWorkers)
                .Include(b => b.Client)
                .Where(b => b.BookingWorkers.Any(bw => bw.WorkerId == workerId)
                         && (b.Status == BookingStatus.Completed || b.Status == BookingStatus.Cancelled))
                .OrderByDescending(b => b.CreatedAt)
                .AsEnumerable());

    public async Task AddWorkerAsync(Guid bookingId, Guid workerId, CancellationToken ct = default)
    {
        db.BookingWorkers.Add(new BookingWorker { BookingId = bookingId, WorkerId = workerId });
        await db.SaveChangesAsync(ct);
    }

    public async Task MarkWorkerArrivedAsync(Guid bookingId, Guid workerId, CancellationToken ct = default)
    {
        await db.BookingWorkers
            .Where(bw => bw.BookingId == bookingId && bw.WorkerId == workerId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(bw => bw.HasArrived, true)
                .SetProperty(bw => bw.ArrivedAt, DateTime.UtcNow), ct);
    }

    public async Task UpdateStatusAsync(Guid bookingId, BookingStatus status, CancellationToken ct = default)
    {
        await db.Bookings
            .Where(b => b.Id == bookingId)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Status, status), ct);
    }
}