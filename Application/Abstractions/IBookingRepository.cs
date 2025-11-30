using OutdoorAdventure.Domain.Entities;

namespace OutdoorAdventure.Application.Abstractions
{
    public interface IBookingRepository
    {
        Task AddAsync(Booking booking, CancellationToken ct);
        Task<Booking?> GetAsync(Guid id, CancellationToken ct);
    }
}
