namespace SnowGoat.web.Models;

public class LiftDetails
{
    public int Id { get; set; }

    public int ResortId { get; set; }

    public Resort Resort { get; set; } = null!;

    public int? TotalLifts { get; set; }

    public int? OpenLifts { get; set; }

    public int? ClosedLifts { get; set; }

    public DateTime? ObservedAt { get; set; }
}