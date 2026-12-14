

namespace WeatherStation26.Models
{
    // The user's settings. They are saved in settings.json and loaded again the next time the app starts.
    public class AppSettings
    {
        // "System" (follow the phone), "Light" or "Dark".
        public string Theme { get; set; } = "System";

        // "Celsius" or "Fahrenheit".
        public string TempUnit { get; set; } = "Celsius";

        // "km/h" or "mph".
        public string WindUnit { get; set; } = "km/h";

        // The place chosen as the default in Settings.
        public string DefaultPlace { get; set; } = "Dublin";

        // The place the user looked at last. The app opens on this place the next time it starts.
        public string LastPlace { get; set; } = "";

        // The names of the places the user marked as favourites.
        public List<string> Favourites { get; set; } = new List<string>();

        // The file name of the picture the user chose (empty if there is none).
        public string PictureFile { get; set; } = "";
    }
}

