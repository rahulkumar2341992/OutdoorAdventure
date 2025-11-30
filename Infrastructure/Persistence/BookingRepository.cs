using Microsoft.EntityFrameworkCore;
using OutdoorAdventure.Application.Abstractions;
using OutdoorAdventure.Domain.Entities;

namespace OutdoorAdventure.Infrastructure.Persistence
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _db;
        public BookingRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Booking booking, CancellationToken ct)
        {
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync(ct);
        }

        public Task<Booking?> GetAsync(Guid id, CancellationToken ct)
            => _db.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);
    }
}
