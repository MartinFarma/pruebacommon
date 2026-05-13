using Farmacity.Apis.Be.Catalog.Brand.V1;
using Microsoft.AspNetCore.Mvc;


namespace pruebaCommon.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController (ILogger<WeatherForecastController> logger, IBrandApiClient brandApiClient) : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

      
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

        [HttpGet("getAllBrands")]
        public IActionResult getAllBrands()
        {
            var brands = brandApiClient.GetAllBrands().ToList();
            return Ok(brands);
        }
        [HttpGet("getBrandById")]
        public IActionResult getBrandById(string brandCode)
        {
            var brand = brandApiClient.GetBrandById(brandCode);
            return Ok(brand);
        }
    }
}
