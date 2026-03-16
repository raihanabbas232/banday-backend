using Banday.Application.Common.Interfaces;
using Banday.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Banday.Infrastructure.Persistence.Repositories;

public class UserRepository(BandayDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Users.Include(u => u.WorkerProfile).FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Phone == phone, ct);

    public async Task<User> CreateAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user;
    }

    public async Task<User> UpdateAsync(User user, CancellationToken ct = default)
    {
        db.Users.Update(user);
        await db.SaveChangesAsync(ct);
        return user;
    }

    public Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Phone == phone, ct);
}