using Banday.Domain.Entities;

namespace Banday.Application.Common.Interfaces;

public interface IRatingRepository
{
    Task<Rating> CreateAsync(Rating rating, CancellationToken ct = default);
    Task<IEnumerable<Rating>> GetByRevieweeIdAsync(Guid revieweeId, CancellationToken ct = default);
    Task<bool> ExistsForBookingAsync(Guid bookingId, Guid reviewerId, CancellationToken ct = default);
}