using OutdoorAdventure.Application.Abstractions;
using OutdoorAdventure.Domain.Policies;
using System.Text.Json;

namespace OutdoorAdventure.Application.Services
{
    public class OpenMeteoWeatherService : IWeatherService
    {
        private readonly HttpClient _http;
        public OpenMeteoWeatherService(HttpClient http) => _http = http;

        // Maps to a single day's snapshot for the given date/location
        public async Task<WeatherSnapshot> GetSnapshotAsync(DateOnly date, double lat, double lon, CancellationToken ct)
        {
            // Request daily summary for the date window
            var start = date.ToString("yyyy-MM-dd");
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&daily=precipitation_probability_max,wind_speed_10m_max,temperature_2m_max,temperature_2m_min&start_date={start}&end_date={start}&timezone=UTC";

            using var resp = await _http.GetAsync(url, ct);
            resp.EnsureSuccessStatusCode();

            using var stream = await resp.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var daily = doc.RootElement.GetProperty("daily");
            double precip = GetFirstOrDefault(daily, "precipitation_probability_max");
            double wind = GetFirstOrDefault(daily, "wind_speed_10m_max");
            double tMax = GetFirstOrDefault(daily, "temperature_2m_max");
            double tMin = GetFirstOrDefault(daily, "temperature_2m_min");
            double avgTemp = Math.Round((tMax + tMin) / 2.0, 1);

            // Open-Meteo doesn't return thunderstorm flag directly; approximate via very high precip probability
            bool thunderstormRisk = precip >= 70;

            return new WeatherSnapshot(
                TemperatureC: avgTemp,
                WindSpeedMps: wind,                   // already in m/s from API
                PrecipProbabilityPercent: precip,
                ThunderstormRisk: thunderstormRisk
            );
        }

        private static double GetFirstOrDefault(JsonElement daily, string prop)
        {
            if (daily.TryGetProperty(prop, out var arr) && arr.ValueKind == JsonValueKind.Array && arr.GetArrayLength() > 0)
                return arr[0].GetDouble();
            return 0;
        }
    }

}
