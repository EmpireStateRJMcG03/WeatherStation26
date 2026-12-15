using System.Text.Json.Serialization;

namespace WeatherStation26.Models;

// The answer from the Open-Meteo place search. "results" is missing from the JSON if nothing was found.
public class GeoResponse
{
    [JsonPropertyName("results")] public List<GeoResult>? Results { get; set; }
}

// One place found by the search.
public class GeoResult
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("country")] public string Country { get; set; } = "";
    [JsonPropertyName("admin1")] public string Region { get; set; } = "";
    [JsonPropertyName("latitude")] public double Latitude { get; set; }
    [JsonPropertyName("longitude")] public double Longitude { get; set; }

    // The text shown in the list, for example "Limerick, Munster, Ireland". It is not part of the JSON.
    [JsonIgnore]
    public string Display
    {
        get
        {
            string text = Name;
            if (Region != "") text = text + ", " + Region;
            if (Country != "") text = text + ", " + Country;
            return text;
        }
    }
}

