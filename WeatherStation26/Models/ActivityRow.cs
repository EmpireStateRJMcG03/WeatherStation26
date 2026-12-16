namespace WeatherStation26.Models;

// One activity in the list on the Planner page, with the forecast for its day and some advice.
public class ActivityRow
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Forecast { get; set; } = "";
    public string Advice { get; set; } = "";
    public string Notes { get; set; } = "";
    public string DoneButtonText { get; set; } = "Mark as done";
}

