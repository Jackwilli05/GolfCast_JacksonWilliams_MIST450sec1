namespace GolfCast_JacksonWilliams_MIST450sec1.Models
{
    public class WeatherData
    {
        public string Name { get; set; } = string.Empty;

        public int Temperature { get; set; }

        public string TemperatureUnit { get; set; } = string.Empty;

        public string WindSpeed { get; set; } = string.Empty;

        public string ShortForecast { get; set; } = string.Empty;

        public string DetailedForecast { get; set; } = string.Empty;

        public int? PrecipitationChance { get; set; }

        public bool IsDaytime { get; set; }

        public string GolfRating { get; set; } = string.Empty;

        public string Recommendation { get; set; } = string.Empty;

        public string ProductSuggestion { get; set; } = string.Empty;
    }
}