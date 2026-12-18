using WeatherStation26.Models;
using WeatherStation26.Services;

namespace WeatherStation26.Pages;

public partial class SettingsPage : ContentPage
{
    // True while the code is filling in the pickers, so that does not count as the user changing a setting.
    private bool loading = false;

    public SettingsPage()
    {
        InitializeComponent();
    }

    // Runs every time the tab is shown. Shows the saved settings in the pickers.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        loading = true;

        ThemePicker.ItemsSource = new List<string> { "System", "Light", "Dark" };
        TempPicker.ItemsSource = new List<string> { "Celsius", "Fahrenheit" };
        WindPicker.ItemsSource = new List<string> { "km/h", "mph" };

        var names = new List<string>();
        foreach (var place in PlaceStore.Load())
        {
            names.Add(place.Name);
        }
        PlacePicker.ItemsSource = names;

        var settings = SettingsStore.Current;
        ThemePicker.SelectedItem = settings.Theme;
        TempPicker.SelectedItem = settings.TempUnit;
        WindPicker.SelectedItem = settings.WindUnit;
        PlacePicker.SelectedItem = settings.DefaultPlace;

        ShowPicture();
        loading = false;
    }

    // Runs when any of the four pickers changes. It saves all four settings and applies the theme.
    private void OnSettingChanged(object? sender, EventArgs e)
    {
        if (loading) return;
        if (ThemePicker.SelectedItem == null || TempPicker.SelectedItem == null
            || WindPicker.SelectedItem == null || PlacePicker.SelectedItem == null) return;

        var settings = SettingsStore.Current;
        settings.Theme = (string)ThemePicker.SelectedItem;
        settings.TempUnit = (string)TempPicker.SelectedItem;
        settings.WindUnit = (string)WindPicker.SelectedItem;

        // If a different default place was chosen, the app switches to it straight away.
        string newDefault = (string)PlacePicker.SelectedItem;
        if (newDefault != settings.DefaultPlace)
        {
            settings.DefaultPlace = newDefault;
            settings.LastPlace = newDefault;
        }
        SettingsStore.Save();

        // The theme changes straight away. The units and the place are used the next time a page is shown.
        SettingsStore.ApplyTheme();
    }

    // Shows the chosen picture, if there is one.
    private void ShowPicture()
    {
        string file = SettingsStore.Current.PictureFile;
        string path = StorageHelper.PathFor(file);

        if (file != "" && File.Exists(path)) PictureImage.Source = ImageSource.FromFile(path);
        else PictureImage.Source = null;
    }

    // Lets the user pick a picture from their device with the FilePicker.
    private async void OnChoosePictureClicked(object? sender, EventArgs e)
    {
        try
        {
            var options = new PickOptions();
            options.PickerTitle = "Choose a picture";
            options.FileTypes = FilePickerFileType.Images;

            var picked = await FilePicker.Default.PickAsync(options);
            if (picked == null) return;   // the user cancelled

            // Copy the picture into the app's data folder, so the app keeps it even if the original is moved.
            // The time is in the file name so a new picture never has the same name as the old one.
            string newName = "picture_" + DateTime.Now.Ticks + Path.GetExtension(picked.FileName);
            string newPath = StorageHelper.PathFor(newName);

            using (var input = await picked.OpenReadAsync())
            using (var output = File.Create(newPath))
            {
                await input.CopyToAsync(output);
            }

            // Delete the old picture, then remember the new one.
            string oldFile = SettingsStore.Current.PictureFile;
            if (oldFile != "" && File.Exists(StorageHelper.PathFor(oldFile)))
            {
                File.Delete(StorageHelper.PathFor(oldFile));
            }
            SettingsStore.Current.PictureFile = newName;
            SettingsStore.Save();

            ShowPicture();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Picture", "Sorry, that picture could not be used.", "OK");
        }
    }

    // Searches for a place by name.
    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        string text = SearchEntry.Text;
        if (text == null || text.Trim() == "")
        {
            SearchStatus.Text = "Type a city name first.";
            return;
        }

        SearchStatus.Text = "Searching...";
        var found = await WeatherService.SearchPlacesAsync(text.Trim());

        if (found == null)
        {
            SearchStatus.Text = "The search failed. Check your internet connection.";
            ResultsList.ItemsSource = null;
        }
        else if (found.Count == 0)
        {
            SearchStatus.Text = "No places found.";
            ResultsList.ItemsSource = null;
        }
        else
        {
            SearchStatus.Text = "Tap a place to add it.";
            ResultsList.ItemsSource = found;
        }
    }

    // Runs when a place in the results is tapped. The place is added to the saved places.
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

        // Update the "Default place" picker so the new place is in the list.
        loading = true;
        var names = new List<string>();
        foreach (var p in PlaceStore.Load())
        {
            names.Add(p.Name);
        }
        PlacePicker.ItemsSource = names;
        PlacePicker.SelectedItem = SettingsStore.Current.DefaultPlace;
        loading = false;

        ResultsList.SelectedItem = null;
        await DisplayAlertAsync("Place added", place.Name + " was added. You can now choose it on the Today page.", "OK");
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
