using Microsoft.AspNetCore.Mvc;
using Farmacity.NetCore.Common.Apis.Controllers;
using Farmacity.NetCore.Common.Apis.Extensions;
using Farmacity.NetCore.Common.Apis.Implementations;
using Farmacity.Napse.Client;
using System.Data.Common;
using Farmacity.Apis.Sys.ApiUtils.Reference.V1;
using Farmacity.Apis.Be.Catalog.Brand.V1;
using Farmacity.Apis.Be.Catalog.Product.V2;
using System.Threading.Tasks;


namespace pruebaCommon.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(
        ILogger<WeatherForecastController> logger,
        IBrandApiClient brandApiClient,
        IProductApiClient productApiClient
    ) : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            logger.LogInformation("GetWeatherForecast called");
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("todas")]
        public IActionResult ObtenerTodasLasMarcas()
        {
            var marcas = brandApiClient
                .GetAllBrands()
                .Where(b => b.Active)
                .ToList();

            return Ok(marcas);
        }
        [HttpGet("product")]
        public async Task<IActionResult> ObtenerPRodcutos()
        {
            var product = await productApiClient.GetProductById("619",  "AR");


            return Ok(product);
        }

        [HttpGet("products/search")]
        public async Task<IActionResult> BuscarProductos([FromQuery] string? sku, [FromQuery] string? ean, [FromQuery] string country = "AR")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sku) && string.IsNullOrWhiteSpace(ean))
                {
                    return BadRequest("Debes proporcionar SKU o EAN para buscar");
                }

                object? resultado = null;

                // Buscar por SKU
                if (!string.IsNullOrWhiteSpace(sku))
                {
                    resultado = await productApiClient.GetProductById(sku, country);
                    if (resultado == null)
                    {
                        return NotFound($"Producto con SKU '{sku}' no encontrado");
                    }
                }

                // Buscar por EAN
                if (!string.IsNullOrWhiteSpace(ean))
                {
                    resultado = await productApiClient.GetProductsByEan(ean, country);
                }

                logger.LogInformation($"Búsqueda de producto ejecutada - SKU: {sku}, EAN: {ean}, País: {country}");
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al buscar productos");
                return StatusCode(500, "Error al procesar la solicitud");
            }
        }
    }
}
