using Microsoft.AspNetCore.Mvc;
using SmartCertify.Domain.Entities;
using SmartCertify.Infrastructure;

namespace SmartCertify.Controllers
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
        private readonly SmartCertifyContext smartCertifyContext;


        public WeatherForecastController(ILogger<WeatherForecastController> logger, SmartCertifyContext smartCertifyContext)
        {
            _logger = logger;
            this.smartCertifyContext = smartCertifyContext;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get()
        {
            //return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            //{
            //    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            //    TemperatureC = Random.Shared.Next(-20, 55),
            //    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            //})
            //.ToArray();

            var model = this.smartCertifyContext.UserProfiles.ToList();
            return Ok(model);
        }
    }
}
