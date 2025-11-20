using Microsoft.AspNetCore.Mvc;

namespace BaseApi.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    private static List<WeatherForecast> listForecasts = [];

    public WeatherForecastController()
    {
        if (listForecasts.Count == 0)
        {
            listForecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToList();
        }
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return listForecasts;
    }

    [HttpPost(Name = "AddWeatherForecast")]
    public IActionResult Post(WeatherForecast forecast)
    {
        listForecasts.Add(forecast);
        return CreatedAtAction(nameof(Get), forecast);
    }

    [HttpDelete("{index}")]
    public IActionResult Delete(int index)
    {
        if (index < 0 || index >= listForecasts.Count)
        {
            return NotFound();
        }

        listForecasts.RemoveAt(index);
        return NoContent();
    }

}
