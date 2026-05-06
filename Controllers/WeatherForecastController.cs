using Microsoft.AspNetCore.Mvc;
using Farmacity.NetCore.Common.Apis.Controllers;
using Farmacity.NetCore.Common.Apis.Extensions;
using Farmacity.NetCore.Common.Apis.Implementations;
using Farmacity.Napse.Client;
using System.Data.Common;
using Farmacity.Apis.Sys.ApiUtils.Reference.V1;
using Farmacity.Apis.Be.Catalog.Brand.V1;   

using Brand = Farmacity.Apis.Be.Catalog.Brand.V1.Brand;
using NapseBrand = Farmacity.Napse.Client.Models.Brand;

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
        //private readonly BrandApiClient _brandApiClient;

        //public WeatherForecastController(ILogger<WeatherForecastController> logger, IBrandApiClient brandApiClient) 
        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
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

        [HttpGet("AllBrands", Name = "GetAllBrands")]
       // public ActionResult<string> GetAlgo(ILogger<WeatherForecastController> logger, IBrandApiClient brandApiClient)
        public ActionResult<string> GetAllBrands()
        {

            /// <inheritdoc />

            //return Task.FromResult(brandApiClient.GetAllBrands());
               
        
        var p = ApplicationStatusHealthCheck.InitialStartingMessage;
        //var brands = brandApiClient;
       // var brands = brandApiClient.GetAllBrands();
            //_logger.LogInformation("GetAlgo endpoint llamado");
            return ("Algo");

        }
    }
}
