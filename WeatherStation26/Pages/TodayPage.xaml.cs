
using WeatherStation26.Models;
using WeatherStation26.Services;

namespace WeatherStation26.Pages;

// The code behind TodayPage.xaml. The XAML file is how the page looks, and this file is what it does.
public partial class TodayPage : ContentPage
{
    // True while the code is filling the picker, so that does not count as the user choosing a place.
    private bool fillingPicker = false;

    public TodayPage()
    {
        InitializeComponent();
    }

    // Runs every time the page is shown (including when you come back to this tab).
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        SettingsStore.ApplyTheme();
        ShowProfilePicture();
        FillPlacePicker();
        await LoadWeatherAsync(false);
    }

    // Puts the names of the saved places in the picker and selects the current place.
    private void FillPlacePicker()
    {
        fillingPicker = true;

        var names = new List<string>();
        foreach (var place in PlaceStore.Load())
        {
            names.Add(place.Name);
        }
        PlacePicker.ItemsSource = names;
        PlacePicker.SelectedItem = PlaceStore.Home().Name;

        fillingPicker = false;
        ShowFavourites();
    }

    // Shows the row of favourite places and sets the text of the favourite button.
    private void ShowFavourites()
    {
        var favourites = SettingsStore.Current.Favourites;
        FavouritesList.ItemsSource = new List<string>(favourites);
        FavouritesList.IsVisible = favourites.Count > 0;

        if (PlaceStore.IsFavourite(PlaceStore.Home().Name)) FavouriteButton.Text = "★ Remove from favourites";
        else FavouriteButton.Text = "☆ Add to favourites";
    }

    // Runs when the favourite button is pressed.
    private void OnFavouriteToggled(object? sender, EventArgs e)
    {
        PlaceStore.ToggleFavourite(PlaceStore.Home().Name);
        ShowFavourites();
    }

    // Runs when a place in the favourites row is pressed. Choosing it in the picker loads its weather.
    private void OnFavouriteClicked(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        PlacePicker.SelectedItem = button.Text;
    }

    // Shows the picture chosen in Settings, if there is one.
    private async void OnSearchPressed(object? sender, EventArgs e)
    {
        string text = PlaceSearch.Text;
        if (text == null || text.Trim() == "")
        {
            ResultsBox.IsVisible = false;
            return;
        }

        StatusLabel.Text = "Searching...";
        var found = await WeatherService.SearchPlacesAsync(text.Trim());

        if (found == null)
        {
            StatusLabel.Text = "The search failed. Check your internet connection.";
            ResultsBox.IsVisible = false;
        }
        else if (found.Count == 0)
        {
            StatusLabel.Text = "No places found.";
            ResultsBox.IsVisible = false;
        }
        else
        {
            StatusLabel.Text = "Tap a place to see its weather.";
            ResultsList.ItemsSource = found;
            ResultsBox.IsVisible = true;
        }
    }

    private async void OnResultSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0) return;
        var chosen = (GeoResult)e.CurrentSelection[0];

        var place = new SavedPlace();
        place.Name = chosen.Name;
        if (chosen.Country != "") place.Name = chosen.Name + ", " + chosen.Country;
        place.Latitude = chosen.Latitude;
        place.Longitude = chosen.Longitude;
        PlaceStore.Add(place);
        PlaceStore.SetLastPlace(place.Name);

        ResultsList.SelectedItem = null;
        ResultsBox.IsVisible = false;
        PlaceSearch.Text = "";

        FillPlacePicker();
        await LoadWeatherAsync(false);
    }
    private void ShowProfilePicture()
    {
        string file = SettingsStore.Current.PictureFile;
        string path = StorageHelper.PathFor(file);

        if (file != "" && File.Exists(path))
        {
            ProfileImage.Source = ImageSource.FromFile(path);
            ProfileImage.IsVisible = true;
        }
        else
        {
            ProfileImage.IsVisible = false;
        }
    }

    // Runs when the user picks a different place.
    private async void OnPlaceChanged(object? sender, EventArgs e)
    {
        if (fillingPicker) return;
        if (PlacePicker.SelectedItem == null) return;

        // Remember the choice, so it is still the chosen place next time.
        PlaceStore.SetLastPlace((string)PlacePicker.SelectedItem);
        ShowFavourites();

        await LoadWeatherAsync(false);
    }

    // Runs when the Refresh button is pressed. true means "download a new forecast even if the saved one is fresh".
    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadWeatherAsync(true);
    }

    // Gets the forecast and puts it on the screen.
    private async Task LoadWeatherAsync(bool forceRefresh)
    {
        StatusLabel.Text = "Loading...";

        var place = PlaceStore.Home();
        var result = await WeatherService.GetForecastAsync(place, forceRefresh);

        // No forecast at all: no internet and nothing saved.
        if (result.Weather == null || result.Weather.Current == null)
        {
            InfoBox.IsVisible = false;
            TipBox.IsVisible = false;
            HoursBox.IsVisible = false;
            StatusLabel.Text = "Could not load the weather. Check your internet connection and press Refresh.";
            return;
        }

        // Data binding: the labels in InfoBox show the properties of this object.
        InfoBox.BindingContext = CurrentInfo.Create(place.Name, result.Weather);
        InfoBox.IsVisible = true;

        // A small animation: the weather fades in.
        InfoBox.Opacity = 0;
        await InfoBox.FadeToAsync(1, 500);

        HoursList.ItemsSource = BuildHours(result.Weather);
        TipLabel.Text = WeatherText.Tip(result.Weather.Current.FeelsLike, result.Weather.Current.WeatherCode);
        TipBox.IsVisible = true;
        HoursBox.IsVisible = true;

        DateTime savedAt = result.SavedAtUtc.ToLocalTime();
        if (result.IsOld) StatusLabel.Text = "Offline: showing a saved forecast from " + savedAt.ToString("HH:mm");
        else StatusLabel.Text = "Updated " + savedAt.ToString("HH:mm");
    }

    // Makes a list of the next 24 hours, starting with the current hour.
    private List<HourRow> BuildHours(WeatherResponse weather)
    {
        var rows = new List<HourRow>();
        if (weather.Hourly == null || weather.Current == null) return rows;

        // The current time looks like 2026-12-11T09:45. Its first 13 letters (up to the hour) are matched against the hourly list.
        string nowHour = "";
        if (weather.Current.Time.Length >= 13) nowHour = weather.Current.Time.Substring(0, 13);

        int start = 0;
        for (int i = 0; i < weather.Hourly.Time.Count; i++)
        {
            if (nowHour != "" && weather.Hourly.Time[i].StartsWith(nowHour))
            {
                start = i;
                break;
            }
        }

        for (int i = start; i < weather.Hourly.Time.Count && i < start + 24; i++)
        {
            var row = new HourRow();
            if (i == start) row.Time = "Now";
            else row.Time = weather.Hourly.Time[i].Substring(11, 2);

            double? temp = WeatherText.At(weather.Hourly.Temperature, i);
            int? code = WeatherText.AtInt(weather.Hourly.WeatherCode, i);
            row.Temp = WeatherText.Temp(temp);
            row.Emoji = WeatherText.Emoji(code);
            rows.Add(row);
        }
        return rows;
    }

    // Opens the Open-Meteo website in the browser.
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
