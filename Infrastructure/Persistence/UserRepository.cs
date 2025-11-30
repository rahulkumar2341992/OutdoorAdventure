using Microsoft.EntityFrameworkCore;
using OutdoorAdventure.Application.Abstractions;
using OutdoorAdventure.Domain.Entities;

namespace OutdoorAdventure.Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(User user, CancellationToken ct)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
        }

        public Task<User?> GetAsync(Guid id, CancellationToken ct)
            => _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    }
}
