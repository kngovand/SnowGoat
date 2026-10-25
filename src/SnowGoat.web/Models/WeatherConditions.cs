using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SnowGoat.web.Models
{
    public class WeatherConditions
    {
    public double Temperature { get; set; }
    public string Forecast { get; set; } = string.Empty;  
    public int BaseDepth { get; set; }
    public double SnowfallLast24Hours { get; set; }
    public double SnowfallLast48Hours { get; set; }
    public double SnowfallLast7Days { get; set; }
    }
}