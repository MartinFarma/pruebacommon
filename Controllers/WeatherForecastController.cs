using Farmacity.Apis.Be.Catalog.Brand.V1;
using Microsoft.AspNetCore.Mvc;

namespace pruebaCommon.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IBrandApiClient _brandApiClient;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IBrandApiClient brandApiClient)
        {
            _logger = logger;
            _brandApiClient = brandApiClient;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        //[HttpGet(Name = "getAllBrands")]
        //public IEnumerable<Brand> getAllBrands()
        //{
        //    return _brandApiClient.GetAllBrands();
        //}
    }
}
