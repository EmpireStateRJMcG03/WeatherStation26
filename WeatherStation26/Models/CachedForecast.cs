using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherStation26.Models
{
    // A forecast saved in a file so the app can still show it when there is no internet.
public class CachedForecast
    {
        // When the forecast was downloaded (in UTC time)
        public DateTime SavedAtUtc { get; set; }
        public WeatherResponse? Waether { get; set; }
    }
    // What WeatherService gives back to a page: the forecast (null if there is none),
    // when it was downloaded, and whether it is an old saved copy because the download failed.
    public class ForecastResult
        {
            public        public WeatherResponse? Waether { get; set; }
? Weather {  get; set; }
            public DataTime SavedAtUtc { get; set; }
            public bool isOld {  get; set; }
        }
}
