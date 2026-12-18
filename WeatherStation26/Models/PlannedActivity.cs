using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherStation26.Models
{
    public class PlannedActivity
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Kind { get; set; } = "";
        public DateTime Date { get; set; }
        public string PlaceName { get; set; } = "";

        public string Notes { get; set; } = "";
        public bool IsDone {get; set;} =  false;
    }
}
