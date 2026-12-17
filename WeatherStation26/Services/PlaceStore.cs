using WeatherStation26.Models;

namespace WeatherStation26.Services;

// Keeps the list of places. The first time the app runs it starts with a few cities.
// Places the user adds in Settings are saved in places.json.
public static class PlaceStore
{
    private const string FileName = "places.json";

    // Gets the list of places.
    public static List<SavedPlace> Load()
    {
        var list = StorageHelper.Load<List<SavedPlace>>(FileName);
        if (list == null || list.Count == 0)
        {
            list = new List<SavedPlace>();
            list.Add(new SavedPlace { Name = "Dublin", Latitude = 53.3498, Longitude = -6.2603 });
            list.Add(new SavedPlace { Name = "Galway", Latitude = 53.2707, Longitude = -9.0568 });
            list.Add(new SavedPlace { Name = "Cork", Latitude = 51.8985, Longitude = -8.4756 });
            list.Add(new SavedPlace { Name = "London", Latitude = 51.5072, Longitude = -0.1276 });
            list.Add(new SavedPlace { Name = "New York", Latitude = 40.7128, Longitude = -74.0060 });
            StorageHelper.Save(FileName, list);
        }
        return list;
    }

    // Finds a place by its name. If it is not in the list, the first place is used.
    public static SavedPlace Find(string name)
    {
        var list = Load();
        foreach (var place in list)
        {
            if (place.Name == name) return place;
        }
        return list[0];
    }

    // The place the app is showing: the one the user looked at last, or the default place on the first run.
    public static SavedPlace Home()
    {
        string name = SettingsStore.Current.LastPlace;
        if (name == "") name = SettingsStore.Current.DefaultPlace;
        return Find(name);
    }

    // Remembers which place the user is looking at.
    public static void SetLastPlace(string name)
    {
        SettingsStore.Current.LastPlace = name;
        SettingsStore.Save();
    }

    // True if the place is one of the user's favourites.
    public static bool IsFavourite(string name)
    {
        return SettingsStore.Current.Favourites.Contains(name);
    }

    // Adds the place to the favourites, or removes it if it is already there.
    public static void ToggleFavourite(string name)
    {
        var favourites = SettingsStore.Current.Favourites;
        if (favourites.Contains(name)) favourites.Remove(name);
        else favourites.Add(name);
        SettingsStore.Save();
    }

    // Adds a place to the list (unless one with the same name is already there).
    public static void Add(SavedPlace newPlace)
    {
        var list = Load();
        foreach (var place in list)
        {
            if (place.Name == newPlace.Name) return;
        }
        list.Add(newPlace);
        StorageHelper.Save(FileName, list);
    }
}
