using Microsoft.AspNetCore.Mvc;

namespace FastApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        // Change static readonly fields to instance readonly fields
        private readonly ITransientGuidService _transient;
        private readonly IScopedGuidService _scoped;
        private readonly ISingletonGuidService _singleton;

        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger , ITransientGuidService transient, IScopedGuidService scoped, ISingletonGuidService singleton)
        {
            _logger = logger;
            _transient = transient;
            _scoped = scoped;
            _singleton = singleton;
        }
        [HttpGet("service-ids")]
        public IActionResult GetServiceIds()
        {
            var serviceIds = new
            {
                TransientServiceId = _transient.GetGuid(),
                ScopedServiceId = _scoped.GetGuid(),
                SingletonServiceId = _singleton.GetGuid()
            };
            return Ok(serviceIds);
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


        [HttpGet("badrequest")]
        public IActionResult BadRequestTest()
        {
            throw new ArgumentException("Invalid input provided");
        }
        [HttpGet("unauthorized")]
        public IActionResult UnauthorizedTest()
        {
            throw new UnauthorizedAccessException("You must be logged in");
        }
        [HttpGet("notfound")]
        public IActionResult NotFoundTest()
        {
            throw new KeyNotFoundException("Resource not found");
        }
        [HttpGet("conflict")]
        public IActionResult ConflictTest()
        {
            throw new InvalidOperationException("Duplicate record detected");
        }
        [HttpGet("servererror")]
        public IActionResult ServerErrorTest()
        {
            int x = 0;
            int y = 5 / x; // Divide by zero
            return Ok(y);
        }





    }
}
