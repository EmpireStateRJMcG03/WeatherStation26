namespace WeatherStation26.Services;

// Small helper methods that turn numbers into text for the screen:
// weather codes into emoji and words, temperatures and winds into the units chosen in Settings, and some advice.
public static class WeatherText
{
    // Open-Meteo describes the weather with a number (a "weather code"). This turns it into an emoji.
    public static string Emoji(int? code)
    {
        if (code == null) return "❓";
        int c = code.Value;

        if (c == 0) return "☀️";
        if (c == 1) return "🌤";
        if (c == 2) return "⛅";
        if (c == 3) return "☁️";
        if (c == 45 || c == 48) return "🌫";
        if (c >= 51 && c <= 57) return "🌦";
        if (c >= 61 && c <= 67) return "🌧";
        if (c >= 71 && c <= 77) return "❄️";
        if (c >= 80 && c <= 82) return "🌧";
        if (c == 85 || c == 86) return "❄️";
        if (c >= 95) return "⛈";
        return "❓";
    }

    // The same weather code as words.
    public static string Describe(int? code)
    {
        if (code == null) return "Unknown";
        int c = code.Value;

        if (c == 0) return "Clear sky";
        if (c == 1) return "Mostly clear";
        if (c == 2) return "Partly cloudy";
        if (c == 3) return "Overcast";
        if (c == 45 || c == 48) return "Fog";
        if (c >= 51 && c <= 57) return "Drizzle";
        if (c >= 61 && c <= 67) return "Rain";
        if (c >= 71 && c <= 77) return "Snow";
        if (c >= 80 && c <= 82) return "Rain showers";
        if (c == 85 || c == 86) return "Snow showers";
        if (c >= 95) return "Thunderstorm";
        return "Unknown";
    }

    // The temperature in the unit chosen in Settings. The forecast always arrives in Celsius.
    public static string Temp(double? celsius)
    {
        if (celsius == null) return "--";
        double value = celsius.Value;

        if (SettingsStore.Current.TempUnit == "Fahrenheit")
        {
            value = value * 9 / 5 + 32;
        }
        // (int) cuts off the decimals, after Math.Round has rounded the number.
        return (int)Math.Round(value) + "°";
    }

    // The wind speed in the unit chosen in Settings. The forecast always arrives in km/h.
    public static string Wind(double? kmh)
    {
        if (kmh == null) return "--";
        double value = kmh.Value;
        string unit = "km/h";

        if (SettingsStore.Current.WindUnit == "mph")
        {
            value = value * 0.621371;
            unit = "mph";
        }
        return (int)Math.Round(value) + " " + unit;
    }

    // One piece of advice on what to wear, based on how it feels and the weather.
    public static string Tip(double feelsLikeC, int weatherCode)
    {
        string tip;
        if (feelsLikeC < 3) tip = "Wrap up warm: a thick coat, hat and gloves.";
        else if (feelsLikeC < 10) tip = "Wear a warm jacket.";
        else if (feelsLikeC < 17) tip = "A light jacket will do.";
        else if (feelsLikeC < 24) tip = "T-shirt weather.";
        else tip = "It is hot. Wear light clothes and drink water.";

        bool raining = (weatherCode >= 51 && weatherCode <= 67) || (weatherCode >= 80 && weatherCode <= 82) || weatherCode >= 95;
        if (raining) tip = tip + " Take an umbrella.";
        return tip;
    }

    // Advice for an activity in the Planner, based on the forecast for that day.
    // A warning sign means the weather could be a problem.
    public static string Advice(string kind, double? high, int? rainChance, double? windKmh)
    {
        if (rainChance != null && rainChance >= 50) return "⚠ Rain is likely. Maybe pick another day.";
        if (windKmh != null && windKmh > 40) return "⚠ Very windy. Maybe pick another day.";
        if (high != null && high < 5) return "⚠ Very cold for " + kind.ToLower() + ".";
        if (kind == "Beach" && high != null && high < 16) return "⚠ Too cold for the beach.";
        return "✔ Good weather for " + kind.ToLower() + ".";
    }

    // Gets item number i from a list of numbers, or null if the list is too short.
    public static double? At(List<double?> list, int i)
    {
        if (i < 0 || i >= list.Count) return null;
        return list[i];
    }

    // The same for a list of whole numbers.
    public static int? AtInt(List<int?> list, int i)
    {
        if (i < 0 || i >= list.Count) return null;
        return list[i];
    }
}
