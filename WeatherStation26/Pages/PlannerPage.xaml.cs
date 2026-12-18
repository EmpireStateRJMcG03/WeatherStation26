using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using System.Diagnostics;
using System.Globalization;
using WeatherStation26.Models;
using WeatherStation26.Services;

namespace WeatherStation26.Pages;

public partial class PlannerPage : ContentPage
{
    private const string FileName = "activities.json";

    // The saved activities.
    private List<PlannedActivity> activities = new List<PlannedActivity>();

    public PlannerPage()
    {
        InitializeComponent();

        KindPicker.ItemsSource = new List<string> { "Run", "Cycle", "Walk", "Football", "Picnic", "Beach" };
        KindPicker.SelectedIndex = 0;
    }

    // Runs every time the tab is shown.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // The forecast covers 7 days, so only those days can be chosen.
        DatePick.MinimumDate = DateTime.Today;
        DatePick.MaximumDate = DateTime.Today.AddDays(6);

        var names = new List<string>();
        foreach (var place in PlaceStore.Load())
        {
            names.Add(place.Name);
        }
        PlacePicker.ItemsSource = names;
        PlacePicker.SelectedItem = PlaceStore.Home().Name;

        var saved = StorageHelper.Load<List<PlannedActivity>>(FileName);
        if (saved != null) activities = saved;
        else activities = new List<PlannedActivity>();

        await ShowActivitiesAsync();
    }

    // Runs when the Add button is pressed.
    private async void OnAddClicked(object? sender, EventArgs e)
    {
        if (TitleEntry.Text == null || TitleEntry.Text.Trim() == "")
        {
            await DisplayAlertAsync("Planner", "Please type a name for the activity.", "OK");
            return;
        }
        if (KindPicker.SelectedItem == null || PlacePicker.SelectedItem == null)
        {
            await DisplayAlertAsync("Planner", "Please choose a type of activity and a place.", "OK");
            return;
        }

        var activity = new PlannedActivity();
        activity.Id = Guid.NewGuid().ToString();
        activity.Title = TitleEntry.Text.Trim();
        activity.Kind = (string)KindPicker.SelectedItem;
        activity.Date = DatePick.Date ?? DateTime.Today;
        activity.PlaceName = (string)PlacePicker.SelectedItem;
        if (NotesEntry.Text != null) activity.Notes = NotesEntry.Text.Trim();

        activities.Add(activity);
        StorageHelper.Save(FileName, activities);

        TitleEntry.Text = "";
        NotesEntry.Text = "";
        await ShowActivitiesAsync();
    }

    // Runs when a "Mark as done" button is pressed. It switches the activity between done and not done.
    private async void OnDoneClicked(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        var row = (ActivityRow)button.BindingContext;

        foreach (var activity in activities)
        {
            if (activity.Id == row.Id) activity.IsDone = !activity.IsDone;
        }
        StorageHelper.Save(FileName, activities);
        await ShowActivitiesAsync();
    }

    // Runs when a Delete button is pressed. The button's BindingContext is the ActivityRow it belongs to.
    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        var row = (ActivityRow)button.BindingContext;

        for (int i = 0; i < activities.Count; i++)
        {
            if (activities[i].Id == row.Id)
            {
                activities.RemoveAt(i);
                break;
            }
        }
        StorageHelper.Save(FileName, activities);
        await ShowActivitiesAsync();
    }

    // Builds the list on the screen. For each activity it looks up the forecast for its day.
    private async Task ShowActivitiesAsync()
    {
        var rows = new List<ActivityRow>();

        foreach (var activity in activities)
        {
            var row = new ActivityRow();
            row.Id = activity.Id;
            row.Title = activity.Title;
            if (activity.IsDone)
            {
                row.Title = "✔ " + activity.Title + " (done)";
                row.DoneButtonText = "Mark as not done";
            }
            row.Notes = activity.Notes;
            row.Detail = activity.Kind + " in " + activity.PlaceName + " on " + activity.Date.ToString("ddd d MMM", CultureInfo.InvariantCulture);

            var place = PlaceStore.Find(activity.PlaceName);
            var result = await WeatherService.GetForecastAsync(place, false);

            if (result.Weather == null || result.Weather.Daily == null)
            {
                row.Forecast = "Forecast not available.";
                row.Advice = "";
            }
            else
            {
                // Find which day in the forecast matches the date of the activity.
                var daily = result.Weather.Daily;
                string wanted = activity.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                int index = daily.Time.IndexOf(wanted);

                if (index < 0)
                {
                    row.Forecast = "No forecast for this day yet.";
                    row.Advice = "";
                }
                else
                {
                    double? high = WeatherText.At(daily.TempMax, index);
                    double? low = WeatherText.At(daily.TempMin, index);
                    int? rain = WeatherText.AtInt(daily.RainChance, index);
                    double? wind = WeatherText.At(daily.WindMax, index);
                    int? code = WeatherText.AtInt(daily.WeatherCode, index);

                    string rainText = "--";
                    if (rain != null) rainText = rain + "%";

                    row.Forecast = WeatherText.Emoji(code) + " " + WeatherText.Describe(code) + ", "
                        + WeatherText.Temp(high) + " / " + WeatherText.Temp(low) + ", rain " + rainText;
                    row.Advice = WeatherText.Advice(activity.Kind, high, rain, wind);
                }
            }
            rows.Add(row);
        }

        ActivityList.ItemsSource = rows;
        EmptyLabel.IsVisible = rows.Count == 0;
    }
}
