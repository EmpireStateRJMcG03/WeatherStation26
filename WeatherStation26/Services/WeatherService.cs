using System.Globalization;
using System.Text.Json;
using WeatherStation26.Models;

namespace WeatherStation26.Services;

// Gets the weather from Open-Meteo (free, with no account or key).
// It also keeps a saved copy (a cache) of every forecast so the app still works without internet.
public static class WeatherService
{
    // One HttpClient is shared. It is the object that downloads things from the internet.
    private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

    // How many minutes a saved forecast counts as fresh.
    private const int FreshMinutes = 30;

    public static async Task<ForecastResult> GetForecastAsync(SavedPlace place, bool forceRefresh)
    {
        string fileName = "forecast_" + MakeFileName(place.Name) + ".json";
        var saved = StorageHelper.Load<CachedForecast>(fileName);

        // 1. If there is a saved copy that is less than 30 minutes old, use it. No download is needed.
        if (!forceRefresh && saved != null && saved.Weather != null)
        {
            double minutesOld = (DateTime.UtcNow - saved.SavedAtUtc).TotalMinutes;
            if (minutesOld < FreshMinutes)
            {
                return new ForecastResult { Weather = saved.Weather, SavedAtUtc = saved.SavedAtUtc, IsOld = false };
            }
        }

        // 2. Otherwise download a new forecast. InvariantCulture makes the numbers use a dot (53.35, not 53,35).
        try
        {
            string lat = place.Latitude.ToString(CultureInfo.InvariantCulture);
            string lon = place.Longitude.ToString(CultureInfo.InvariantCulture);
            string url = "https://api.open-meteo.com/v1/forecast?latitude=" + lat + "&longitude=" + lon
                + "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m"
                + "&hourly=temperature_2m,weather_code"
                + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max"
                + "&timezone=auto&forecast_days=7";

            string json = await Http.GetStringAsync(url);
            var weather = JsonSerializer.Deserialize<WeatherResponse>(json);

            if (weather != null)
            {
                var fresh = new CachedForecast { SavedAtUtc = DateTime.UtcNow, Weather = weather };
                StorageHelper.Save(fileName, fresh);
                return new ForecastResult { Weather = weather, SavedAtUtc = fresh.SavedAtUtc, IsOld = false };
            }
        }
        catch (Exception)
        {
            // The download failed (no internet, for example). Carry on to step 3.
        }

        // 3. The download failed, so use the old saved copy if there is one.
        if (saved != null && saved.Weather != null)
        {
            return new ForecastResult { Weather = saved.Weather, SavedAtUtc = saved.SavedAtUtc, IsOld = true };
        }

        // 4. Nothing at all. The page checks for Weather being null and shows a message.
        return new ForecastResult();
    }

    // Searches for places by name. Returns null if the search failed (for example, no internet).
    public static async Task<List<GeoResult>?> SearchPlacesAsync(string text)
    {
        try
        {
            string url = "https://geocoding-api.open-meteo.com/v1/search?name=" + Uri.EscapeDataString(text)
                + "&count=5&language=en&format=json";
            string json = await Http.GetStringAsync(url);
            var response = JsonSerializer.Deserialize<GeoResponse>(json);

            if (response == null || response.Results == null) return new List<GeoResult>();
            return response.Results;
        }
        catch (Exception)
        {
            return null;
        }
    }

    // Turns a place name into something safe to use in a file name, for example "New York" becomes "New_York".
    private static string MakeFileName(string name)
    {
        string result = "";
        foreach (char letter in name)
        {
            if (char.IsLetterOrDigit(letter)) result = result + letter;
            else result = result + "_";
        }
        return result;
    }
}
