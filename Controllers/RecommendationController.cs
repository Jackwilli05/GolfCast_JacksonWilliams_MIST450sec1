using Microsoft.AspNetCore.Mvc;
using GolfCast_JacksonWilliams_MIST450sec1.Models;
using GolfCast_JacksonWilliams_MIST450sec1.Services;

namespace GolfCast_JacksonWilliams_MIST450sec1.Controllers
{
    public class RecommendationController : Controller
    {
        private readonly NoaaWeatherService _weatherService;
        private readonly GolfRecommendationService _recommendationService;

        public RecommendationController(
            NoaaWeatherService weatherService,
            GolfRecommendationService recommendationService)
        {
            _weatherService = weatherService;
            _recommendationService = recommendationService;
        }

        public async Task<IActionResult> Index(string city = "Morgantown")
        {
            if (city != "Morgantown" &&
                city != "Pittsburgh" &&
                city != "Washington DC")
            {
                city = "Morgantown";
            }

            ViewBag.SelectedCity = city;

            try
            {
                var forecasts = await _weatherService.GetForecastAsync(city);

                _recommendationService.GenerateRecommendations(forecasts);

                return View(forecasts);
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage =
                    "Weather data is currently unavailable. Please try again later.";

                return View(new List<WeatherData>());
            }
        }
    }
}