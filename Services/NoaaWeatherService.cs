using System.Text.Json;
using GolfCast_JacksonWilliams_MIST450sec1.Models;

namespace GolfCast_JacksonWilliams_MIST450sec1.Services
{
    public class NoaaWeatherService
    {
        private readonly HttpClient _httpClient;

        public NoaaWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.UserAgent
                .ParseAdd("GolfCast/1.0");

            _httpClient.DefaultRequestHeaders.Accept
                .ParseAdd("application/geo+json");
        }

        public async Task<List<WeatherData>> GetForecastAsync(string city)
        {
            string coordinates = city switch
            {
                "Pittsburgh" => "40.4406,-79.9959",
                "Washington DC" => "38.9072,-77.0369",
                _ => "39.6295,-79.9559"
            };

            string pointUrl =
                $"https://api.weather.gov/points/{coordinates}";

            string pointResponse =
                await _httpClient.GetStringAsync(pointUrl);

            using var pointDocument =
                JsonDocument.Parse(pointResponse);

            string forecastUrl = pointDocument.RootElement
                .GetProperty("properties")
                .GetProperty("forecast")
                .GetString()!;

            string forecastResponse =
                await _httpClient.GetStringAsync(forecastUrl);

            using var forecastDocument =
                JsonDocument.Parse(forecastResponse);

            var periods = forecastDocument.RootElement
                .GetProperty("properties")
                .GetProperty("periods");

            var forecasts = new List<WeatherData>();

            foreach (var period in periods.EnumerateArray())
            {
                if (!period.GetProperty("isDaytime").GetBoolean())
                {
                    continue;
                }

                int? precipitation = null;

                if (period.TryGetProperty(
                    "probabilityOfPrecipitation", out var probability))
                {
                    if (probability.TryGetProperty("value", out var value)
                        && value.ValueKind == JsonValueKind.Number)
                    {
                        precipitation = value.GetInt32();
                    }
                }

                forecasts.Add(new WeatherData
                {
                    Name = period.GetProperty("name").GetString()!,
                    Temperature = period.GetProperty("temperature").GetInt32(),
                    TemperatureUnit = period.GetProperty("temperatureUnit").GetString()!,
                    WindSpeed = period.GetProperty("windSpeed").GetString()!,
                    ShortForecast = period.GetProperty("shortForecast").GetString()!,
                    DetailedForecast = period.GetProperty("detailedForecast").GetString()!,
                    PrecipitationChance = precipitation,
                    IsDaytime = true
                });
            }

            return forecasts.Take(7).ToList();
        }
    }
}