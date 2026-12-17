using System.Globalization;
using WeatherStation26.Models;
using WeatherStation26.Services;

namespace WeatherStation26.Pages;

public partial class WeekPage : ContentPage
{
    public WeekPage()
    {
        InitializeComponent();
    }

    // Runs every time the tab is shown.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadWeekAsync(false);
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadWeekAsync(true);
    }

    // Gets the forecast and fills the list with one row for each day.
    private async Task LoadWeekAsync(bool forceRefresh)
    {
        var place = PlaceStore.Home();
        PlaceLabel.Text = place.Name;
        StatusLabel.Text = "Loading...";

        var result = await WeatherService.GetForecastAsync(place, forceRefresh);
        if (result.Weather == null || result.Weather.Daily == null)
        {
            DaysList.ItemsSource = null;
            StatusLabel.Text = "Could not load the weather. Check your internet connection and press Refresh.";
            return;
        }

        var daily = result.Weather.Daily;
        var rows = new List<DayRow>();

        for (int i = 0; i < daily.Time.Count && i < 7; i++)
        {
            var row = new DayRow();

            // The date arrives as text like 2026-12-11. It is turned into a date so it can be shown as "Fri 11 Dec".
            DateTime date;
            if (DateTime.TryParseExact(daily.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                if (i == 0) row.Day = "Today";
                else row.Day = date.ToString("ddd d MMM", CultureInfo.InvariantCulture);
            }
            else
            {
                row.Day = daily.Time[i];
            }

            int? code = WeatherText.AtInt(daily.WeatherCode, i);
            row.Emoji = WeatherText.Emoji(code);
            row.Description = WeatherText.Describe(code);
            row.HighLow = WeatherText.Temp(WeatherText.At(daily.TempMax, i)) + " / " + WeatherText.Temp(WeatherText.At(daily.TempMin, i));
            row.Wind = WeatherText.Wind(WeatherText.At(daily.WindMax, i));

            int? rain = WeatherText.AtInt(daily.RainChance, i);
            if (rain != null) row.Rain = rain + "%";
            else row.Rain = "--";

            rows.Add(row);
        }

        DaysList.ItemsSource = rows;

        DateTime savedAt = result.SavedAtUtc.ToLocalTime();
        if (result.IsOld) StatusLabel.Text = "Offline: showing a saved forecast from " + savedAt.ToString("HH:mm");
        else StatusLabel.Text = "Updated " + savedAt.ToString("HH:mm");
    }
}
