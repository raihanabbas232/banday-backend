using Banday.Application.Common.Interfaces;
using Banday.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Banday.Infrastructure.Persistence.Repositories;

public class RatingRepository(BandayDbContext db) : IRatingRepository
{
    public async Task<Rating> CreateAsync(Rating rating, CancellationToken ct = default)
    {
        db.Ratings.Add(rating);
        await db.SaveChangesAsync(ct);
        return rating;
    }

    public async Task<IEnumerable<Rating>> GetByRevieweeIdAsync(Guid revieweeId, CancellationToken ct = default) =>
        await db.Ratings
            .Include(r => r.Reviewer)
            .Where(r => r.RevieweeId == revieweeId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public Task<bool> ExistsForBookingAsync(Guid bookingId, Guid reviewerId, CancellationToken ct = default) =>
        db.Ratings.AnyAsync(r => r.BookingId == bookingId && r.ReviewerId == reviewerId, ct);
}