using OutdoorAdventure.Domain.Policies;

namespace OutdoorAdventure.Application.Abstractions
{
    public interface IWeatherService
    {
        Task<WeatherSnapshot> GetSnapshotAsync(DateOnly date, double lat, double lon, CancellationToken ct);
    }
}
