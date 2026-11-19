using System.ComponentModel.DataAnnotations;

namespace SnowGoat.web.Models;

public class WeatherConditions
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Resort id must be a positive integer.")]
    public int ResortId { get; set; }

    [Range(-100, 150, ErrorMessage = "Temperature must be between -100 and 150 degrees Fahrenheit.")]
    public double? TemperatureFahrenheit { get; set; }

    [StringLength(100, ErrorMessage = "Forecast must be 100 characters or less.")]
    public string? Forecast { get; set; }

    [Range(0, 500, ErrorMessage = "Base depth must be a non-negative integer.")]
    public int? BaseDepth { get; set; }

    [Range(0, 500, ErrorMessage = "Snowfall 24 hours must be a non-negative double.")]
    public double? SnowfallLast24Hours { get; set; }

    [Range(0, 500, ErrorMessage = "Snowfall 48 hours must be a non-negative double.")]
    public double? SnowfallLast48Hours { get; set; }

    [Range(0, 500, ErrorMessage = "Snowfall 7 days must be a non-negative double.")]
    public double? SnowfallLast7Days { get; set; }

    public DateTime? ObservedAt { get; set; }
}