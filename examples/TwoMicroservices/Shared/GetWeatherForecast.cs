using MediatR;
using Orbit.MediatR;

namespace Shared;

[DistributedRequest("one")]
public class GetWeatherForecast : IRequest<WeatherForecast[]>
{
    
}

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}