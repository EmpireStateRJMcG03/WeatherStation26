using WeatherStation26.Models;

namespace WeatherStation26.Services;

// Keeps the user's settings. "static" means there is only one copy, shared by every page.
public static class SettingsStore
{
    private const string FileName = "settings.json";
    private static AppSettings? current;

    // The settings. They are loaded from the file the first time they are needed.
    public static AppSettings Current
    {
        get
        {
            if (current == null)
            {
                current = StorageHelper.Load<AppSettings>(FileName);
                if (current == null) current = new AppSettings();
            }
            return current;
        }
    }

    // Writes the settings to the file.
    public static void Save()
    {
        StorageHelper.Save(FileName, Current);
    }

    // Makes the whole app light, dark or the same as the phone, depending on the Theme setting.
    public static void ApplyTheme()
    {
        var app = Microsoft.Maui.Controls.Application.Current;
        if (app == null) return;

        if (Current.Theme == "Light") app.UserAppTheme = AppTheme.Light;
        else if (Current.Theme == "Dark") app.UserAppTheme = AppTheme.Dark;
        else app.UserAppTheme = AppTheme.Unspecified;
    }
}
