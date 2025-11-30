namespace OutdoorAdventure.Domain.Policies
{
    public interface IWeatherPolicy
    {
        bool IsGood(WeatherSnapshot snapshot, out string? reason);
    }

    public record WeatherSnapshot(
        double TemperatureC,
        double WindSpeedMps,
        double PrecipProbabilityPercent,
        bool ThunderstormRisk
    );
}
