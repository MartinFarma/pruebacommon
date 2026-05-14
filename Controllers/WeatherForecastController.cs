using Microsoft.AspNetCore.Mvc;
using Farmacity.Apis.Be.Catalog.Product.V2;
using Microsoft.Extensions.Logging;

namespace pruebaCommon.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(IProductApiClient productApiClient
, ILogger<WeatherForecastController> logger) : ControllerBase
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

        [HttpGet("productBySku")]
        public async Task<IActionResult> ObtenerProdcutosBySku(string sku)
        {
            var product = await productApiClient.GetProductById(sku, "AR");
            return Ok(product);
        }

        [HttpGet("productByEan")]
        public async Task<IActionResult> ObtenerProdcutosByEan(string ean)
        {
            var product = await productApiClient.GetProductByEan(ean, "AR");
            return Ok(product);
        }


    }
}
