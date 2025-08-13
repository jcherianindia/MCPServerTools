using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace WeatherToolsServer
{
    [McpServerToolType]
    public class WeatherInfo
    {
        private readonly HttpClient _httpClient;

        public WeatherInfo()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherMcpServer/1.0 (contact@example.com)");
        }

        [McpServerTool, Description("Get weather forecast for a US state and city.")]
        public async Task<string> Get(string state, string city)
        {
            if (string.IsNullOrWhiteSpace(state) || string.IsNullOrWhiteSpace(city))
                return JsonSerializer.Serialize(new { error = "Please provide both state and city." });

            try
            {
                // Step 1: Geocode
                string geoUrl = $"https://nominatim.openstreetmap.org/search?city={Uri.EscapeDataString(city)}&state={Uri.EscapeDataString(state)}&country=USA&format=json&limit=1";
                var geoResult = await _httpClient.GetFromJsonAsync<List<NominatimResult>>(geoUrl);

                if (geoResult == null || geoResult.Count == 0)
                    return JsonSerializer.Serialize(new { error = "Location not found." });

                if (string.IsNullOrWhiteSpace(geoResult[0].Lat) || string.IsNullOrWhiteSpace(geoResult[0].Lon))
                    return JsonSerializer.Serialize(new { error = "Latitude or longitude not found for location." });

                double lat = double.TryParse(geoResult[0].Lat, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLat) ? parsedLat : throw new Exception("Invalid latitude format.");
                double lon = double.TryParse(geoResult[0].Lon, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLon) ? parsedLon : throw new Exception("Invalid longitude format.");

                // Step 2: Get forecast URL
                string pointsUrl = $"https://api.weather.gov/points/{lat},{lon}";
                var pointsResp = await _httpClient.GetFromJsonAsync<PointsResponse>(pointsUrl);

                if (pointsResp?.Properties?.Forecast == null)
                    return JsonSerializer.Serialize(new { error = "Forecast URL not found for location." });

                // Step 3: Fetch forecast
                var forecastResp = await _httpClient.GetFromJsonAsync<ForecastResponse>(pointsResp.Properties.Forecast);

                if (forecastResp?.Properties?.Periods == null)
                    return JsonSerializer.Serialize(new { error = "Forecast data not available." });

                // Step 4: Map
                var forecasts = forecastResp.Properties.Periods
                    .Take(5)
                    .Select(p => new WeatherForecast
                    {
                        Date = DateOnly.FromDateTime(DateTime.Parse(p.StartTime ?? DateTime.Now.ToString("o"))),
                        TemperatureC = (int)((p.Temperature - 32) * 5 / 9),
                        Summary = p.ShortForecast
                    })
                    .ToArray();

                return JsonSerializer.Serialize(forecasts, new JsonSerializerOptions { WriteIndented = true });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { error = $"Error retrieving weather: {ex.Message}" });
            }
        }
    }

    public class WeatherForecast
    {
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public string? Summary { get; set; }
    }

    public class NominatimResult
    {
        public string? Lat { get; set; }
        public string? Lon { get; set; }
    }

    public class PointsResponse
    {
        public PointsProperties? Properties { get; set; }
    }

    public class PointsProperties
    {
        public string? Forecast { get; set; }
    }

    public class ForecastResponse
    {
        public ForecastProperties? Properties { get; set; }
    }

    public class ForecastProperties
    {
        public List<Period>? Periods { get; set; }
    }

    public class Period
    {
        public string? StartTime { get; set; }
        public int Temperature { get; set; }
        public string? ShortForecast { get; set; }
    }
}
