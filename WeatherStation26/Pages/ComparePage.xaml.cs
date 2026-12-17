using WeatherStation26.Models;
using WeatherStation26.Services;

namespace WeatherStation26.Pages;

public partial class ComparePage : ContentPage
{
    public ComparePage()
    {
        InitializeComponent();
    }

    // Runs every time the tab is shown. Fills both pickers with the saved places.
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var names = new List<string>();
        foreach (var place in PlaceStore.Load())
        {
            names.Add(place.Name);
        }

        // Only fill the pickers the first time, so the user's choices are not reset.
        if (LeftPicker.ItemsSource == null)
        {
            LeftPicker.ItemsSource = names;
            RightPicker.ItemsSource = names;
            LeftPicker.SelectedIndex = 0;
            if (names.Count > 1) RightPicker.SelectedIndex = 1;
            else RightPicker.SelectedIndex = 0;
        }
    }

    // Runs when the Compare button is pressed.
    private async void OnCompareClicked(object? sender, EventArgs e)
    {
        if (LeftPicker.SelectedItem == null || RightPicker.SelectedItem == null)
        {
            await DisplayAlertAsync("Compare", "Please choose two places first.", "OK");
            return;
        }

        StatusLabel.Text = "Loading...";
        var leftPlace = PlaceStore.Find((string)LeftPicker.SelectedItem);
        var rightPlace = PlaceStore.Find((string)RightPicker.SelectedItem);

        var leftResult = await WeatherService.GetForecastAsync(leftPlace, false);
        var rightResult = await WeatherService.GetForecastAsync(rightPlace, false);

        if (leftResult.Weather == null || rightResult.Weather == null)
        {
            StatusLabel.Text = "Could not load the weather for both places. Check your internet connection.";
            return;
        }

        var left = CurrentInfo.Create(leftPlace.Name, leftResult.Weather);
        var right = CurrentInfo.Create(rightPlace.Name, rightResult.Weather);

        // Data binding: each column shows the properties of its CurrentInfo.
        LeftBox.BindingContext = left;
        RightBox.BindingContext = right;
        LeftBox.IsVisible = true;
        RightBox.IsVisible = true;
        StatusLabel.Text = "";

        SummaryLabel.Text = MakeSummary(left, right);
        SummaryBox.IsVisible = true;
    }

    // Makes the sentence that says which place is warmer and which is drier.
    private string MakeSummary(CurrentInfo left, CurrentInfo right)
    {
        string summary = "";

        double difference = left.TempC - right.TempC;
        if (Math.Abs(difference) < 0.5)
        {
            summary = left.PlaceName + " and " + right.PlaceName + " have about the same temperature.";
        }
        else if (difference > 0)
        {
            summary = left.PlaceName + " is warmer than " + right.PlaceName + ".";
        }
        else
        {
            summary = right.PlaceName + " is warmer than " + left.PlaceName + ".";
        }

        // -1 means the rain chance is not known.
        if (left.RainPercent >= 0 && right.RainPercent >= 0 && left.RainPercent != right.RainPercent)
        {
            if (left.RainPercent < right.RainPercent) summary = summary + " " + left.PlaceName + " is likely to be drier.";
            else summary = summary + " " + right.PlaceName + " is likely to be drier.";
        }
        return summary;
    }

    private async void OnCreditTapped(object? sender, TappedEventArgs e)
    {
        try
        {
            await Launcher.OpenAsync("https://open-meteo.com/");
        }
        catch (Exception)
        {
            // No browser available. Do nothing.
        }
    }
}
