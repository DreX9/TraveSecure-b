using MediatR;
using System.Text.Json;
using TravelSecure.Core.Entities;

namespace TravelSecure.Aplication.Weather.Queries;

public record GetWeatherByCityQuery(string City) : IRequest<WeatherEntity>;

public class GetWeatherByCityQueryHandler : IRequestHandler<GetWeatherByCityQuery, WeatherEntity>
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "e6ea39e041d47919021a46041574afe1";

    public GetWeatherByCityQueryHandler(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<WeatherEntity> Handle(GetWeatherByCityQuery request, CancellationToken cancellationToken)
    {
        string url = $"https://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(request.City)}&appid={ApiKey}&units=metric&lang=es";

        var response = await _httpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error al consultar OpenWeather");
        }

        string json = await response.Content.ReadAsStringAsync(cancellationToken);
        using JsonDocument doc = JsonDocument.Parse(json);

        var root = doc.RootElement;

        return new WeatherEntity
        {
            Name = root.GetProperty("name").GetString()!,
            Country = root.GetProperty("sys").GetProperty("country").GetString()!,
            Temp = root.GetProperty("main").GetProperty("temp").GetDecimal(),
            FeelsLike = root.GetProperty("main").GetProperty("feels_like").GetDecimal(),
            Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
            Description = root.GetProperty("weather")[0].GetProperty("description").GetString()!,
            WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDecimal(),
            Pressure = root.GetProperty("main").GetProperty("pressure").GetInt32(),
            Visibility = root.GetProperty("visibility").GetInt32(),
            Timezone = root.GetProperty("timezone").GetInt32(),
            Latitude = root.GetProperty("coord").GetProperty("lat").GetDouble(),
            Longitude = root.GetProperty("coord").GetProperty("lon").GetDouble()
        };
    }
}
