using System.Text.Json;

namespace WeatherStation26.Services;

// Saves and loads objects as JSON text files in the app's own data folder.
// FileSystem.AppDataDirectory is a private folder that every app gets, on Windows and on Android.
public static class StorageHelper
{
    // The full path of a file in the app data folder.
    public static string PathFor(string fileName)
    {
        return Path.Combine(FileSystem.AppDataDirectory, fileName);
    }

    // Turns an object into JSON text and writes it to a file. T means "any type of object".
    public static void Save<T>(string fileName, T data)
    {
        try
        {
            string json = JsonSerializer.Serialize(data);
            File.WriteAllText(PathFor(fileName), json);
        }
        catch (Exception)
        {
            // If saving fails the app carries on. The data is just not remembered next time.
        }
    }

    // Reads a JSON file and turns it back into an object. Returns null if there is no file or it is broken.
    public static T? Load<T>(string fileName) where T : class
    {
        try
        {
            string path = PathFor(fileName);
            if (!File.Exists(path)) return null;
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json);
        }
        catch (Exception)
        {
            return null;
        }
    }
}

