using System.Text.Json.Serialization;

namespace WeatherStation26.Models;

// These classes match the JSON that Open-Meteo sends back.
// [JsonPropertyName] tells the JSON reader which C# property belongs to which name in the JSON.
public class WeatherResponse
{
    [JsonPropertyName("current")] public CurrentData? Current { get; set; }
    [JsonPropertyName("hourly")] public HourlyData? Hourly { get; set; }
    [JsonPropertyName("daily")] public DailyData? Daily { get; set; }
}

// The weather right now.
public class CurrentData
{
    [JsonPropertyName("time")] public string Time { get; set; } = "";
    [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
    [JsonPropertyName("apparent_temperature")] public double FeelsLike { get; set; }
    [JsonPropertyName("relative_humidity_2m")] public int Humidity { get; set; }
    [JsonPropertyName("weather_code")] public int WeatherCode { get; set; }
    [JsonPropertyName("wind_speed_10m")] public double WindSpeed { get; set; }
}

// The hour by hour forecast. Each list has one item for every hour, and item number 5 in each list
// belongs to the same hour. The "?" after double and int means a value can be missing (null).
public class HourlyData
{
    [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
    [JsonPropertyName("temperature_2m")] public List<double?> Temperature { get; set; } = new();
    [JsonPropertyName("weather_code")] public List<int?> WeatherCode { get; set; } = new();
}

// The day by day forecast, in the same style: one list per measurement, one item per day.
public class DailyData
{
    [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
    [JsonPropertyName("weather_code")] public List<int?> WeatherCode { get; set; } = new();
    [JsonPropertyName("temperature_2m_max")] public List<double?> TempMax { get; set; } = new();
    [JsonPropertyName("temperature_2m_min")] public List<double?> TempMin { get; set; } = new();
    [JsonPropertyName("precipitation_probability_max")] public List<int?> RainChance { get; set; } = new();
    [JsonPropertyName("wind_speed_10m_max")] public List<double?> WindMax { get; set; } = new();
}

