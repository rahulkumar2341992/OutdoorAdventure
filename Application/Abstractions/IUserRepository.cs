using OutdoorAdventure.Domain.Entities;

namespace OutdoorAdventure.Application.Abstractions
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken ct);
        Task<User?> GetAsync(Guid id, CancellationToken ct);
    }
}
