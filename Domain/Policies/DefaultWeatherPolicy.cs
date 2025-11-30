namespace OutdoorAdventure.Domain.Policies
{
    public class DefaultWeatherPolicy : IWeatherPolicy
    {
        // Tweak thresholds as needed
        private const double MaxPrecipPct = 40;
        private const double MaxWind = 12; // m/s (~43 km/h)
        private const double MinTemp = -5;
        private const double MaxTemp = 36;

        public bool IsGood(WeatherSnapshot w, out string? reason)
        {
            if (w.ThunderstormRisk) { reason = "Thunderstorm risk."; return false; }
            if (w.PrecipProbabilityPercent > MaxPrecipPct) { reason = $"High precipitation probability ({w.PrecipProbabilityPercent}%)."; return false; }
            if (w.WindSpeedMps > MaxWind) { reason = $"High wind ({w.WindSpeedMps} m/s)."; return false; }
            if (w.TemperatureC < MinTemp || w.TemperatureC > MaxTemp) { reason = $"Unsafe temperature ({w.TemperatureC}°C)."; return false; }

            reason = null;
            return true;
        }
    }
}
