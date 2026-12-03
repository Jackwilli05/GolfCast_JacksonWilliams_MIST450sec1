using GolfCast_JacksonWilliams_MIST450sec1.Models;

namespace GolfCast_JacksonWilliams_MIST450sec1.Services
{
    public class GolfRecommendationService
    {
        public void GenerateRecommendations(List<WeatherData> forecasts)
        {
            foreach (var weather in forecasts)
            {
                string conditions = 
                    (weather.ShortForecast + " " +
                    weather.DetailedForecast).ToLower();

                if (conditions.Contains("thunder") ||
                    conditions.Contains("lightning") ||
                    conditions.Contains("snow") ||
                    conditions.Contains("freezing rain") ||
                    conditions.Contains("hail"))
                {
                    weather.GolfRating = "Poor";
                    weather.Recommendation =
                        "Avoid outdoor golfing due to hazardous weather conditions.";
                    weather.ProductSuggestion =
                        "Indoor golf simulators or indoor golf lessons.";
                }
                else if (weather.Temperature < 40)
                {
                    weather.GolfRating = "Poor";
                    weather.Recommendation =
                        "Temperatures are too cold for comfortable golfing.";
                    weather.ProductSuggestion =
                        "Indoor golf simulators and winter golf apparel.";
                }
                else if (weather.PrecipitationChance >= 60)
                {
                    weather.GolfRating = "Poor";
                    weather.Recommendation =
                        "High chance of precipitation. Consider rescheduling.";
                    weather.ProductSuggestion =
                        "Indoor golf facilities and waterproof golf bags.";
                }
                else if (weather.Temperature >= 90)
                {
                    weather.GolfRating = "Fair";
                    weather.Recommendation =
                        "High temperatures may make golfing uncomfortable. Consider cooler days.";
                    weather.ProductSuggestion =
                        "Insulated water bottles, sunscreen, and cooling towels.";
                }
                else if (weather.PrecipitationChance >= 30 ||
                         conditions.Contains("rain") ||
                         conditions.Contains("showers"))
                {
                    weather.GolfRating = "Fair";
                    weather.Recommendation =
                        "Rain is possible. Check conditions before booking a tee time.";
                    weather.ProductSuggestion =
                        "Waterproof golf shoes, umbrellas, and rain jackets.";
                }
                else if (weather.Temperature < 60)
                {
                    weather.GolfRating = "Fair";
                    weather.Recommendation =
                        "Cool conditions. Wear appropriate layers and check course availability.";
                    weather.ProductSuggestion =
                        "Golf jackets, thermal clothing, and winter golf gloves.";
                }
                else if (weather.PrecipitationChance == null)
                {
                    weather.GolfRating = "Unknown";
                    weather.Recommendation =
                        "Precipitation data is unavailable. Check the detailed forecast.";
                    weather.ProductSuggestion =
                        "Weather planning and flexible tee time reservations.";
                }
                else
                {
                    weather.GolfRating = "Excellent";
                    weather.Recommendation =
                        "Favorable forecast for planning a round of golf.";
                    weather.ProductSuggestion =
                        "Golf balls, sunscreen, golf apparel, and local tee time reservations.";
                }
            }
        }
    }
}