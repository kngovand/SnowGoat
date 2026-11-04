namespace SnowGoat.web.Models;

public class WeatherConditions
{
    public int Id { get; set; }

    public int ResortId { get; set; }

    public Resort Resort { get; set; } = null!;

    public double? TemperatureFahrenheit { get; set; }

    public string? Forecast { get; set; } = string.Empty;

    public int? BaseDepth { get; set; }

    public double? SnowfallLast24Hours { get; set; }

    public double? SnowfallLast48Hours { get; set; }

    public double SnowfallLast7Days { get; set; }

    public DateTime? ObservedAt { get; set; }
}