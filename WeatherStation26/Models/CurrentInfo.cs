
using WeatherStation26.Services;

namespace WeatherStation26.Models
{
    // The weather right now as text that is ready to show on the screen.
    // The XAML pages use data binding: a label with Text="{Binding Temperature}" shows the Temperature property of this class.
    public class CurrentInfo
    {
        public string PlaceName { get; set; } = "";
        public string Emoji { get; set; } = "";
        public string Temperature   { get; set; } = "--";
        public string Description { get; set; } = "";
        public string FeelsLike { get; set; } = "";
        public string HighLow { get; set; } = "";
        public string Rain { get; set; } = "--";
        public string Wind { get; set; } = "--";
        public string Humidity { get; set; } = "--";
        // The plain numbers, kept so the Compare page can work out which place is warmer or drier.
        public double TempC { get; set; }
        public int RainPercent { get; set; } = -1;

        // Builds a CurrentInfo from a downloaded forecast.
        public static CurrentInfo Create(string placeName, WeatherResponse weather)
        {
            var info = new CurrentInfo();
            info.PlaceName = placeName;

            if (weather.Current != null)
            {
                info.Emoji = WeatherText.Emoji(weather.Current.WeatherCode);
                info.Temperature = WeatherText.Temp(weather.Current.Temperature);
                info.Description = WeatherText.Describe(weather.Current.WeatherCode);
                info.FeelsLike = "Feels like " + WeatherText.Temp(weather.Current.FeelsLike);
                info.Wind = WeatherText.Wind(weather.Current.WindSpeed);
                info.Humidity = weather.Current.Humidity + "%";
                info.TempC = weather.Current.Temperature;
            }

            // Today's high, low and rain chance are the first item (number 0) in the daily lists.
            if (weather.Daily != null)
            {
                double? high = WeatherText.At(weather.Daily.TempMax, 0);
                double? low = WeatherText.At(weather.Daily.TempMin, 0);
                info.HighLow = "High " + WeatherText.Temp(high) + "   Low " + WeatherText.Temp(low);

                int? rain = WeatherText.AtInt(weather.Daily.RainChance, 0);
                if (rain != null)
                {
                    info.Rain = rain + "%";
                    info.RainPercent = rain.Value;
                }
            }
            return info;
        }
    }


}


