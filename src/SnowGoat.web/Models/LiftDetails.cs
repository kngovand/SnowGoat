using System.ComponentModel.DataAnnotations;

namespace SnowGoat.web.Models;

public class LiftDetails
{
    public int Id { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Resort id must be a positive integer.")]
    public int ResortId { get; set; }

    [Range(0, 500, ErrorMessage = "Total lifts must be a non-negative integer.")]
    public int? TotalLifts { get; set; }

    [Range(0, 500, ErrorMessage = "Open lifts must be a non-negative integer.")]
    public int? OpenLifts { get; set; }

    [Range(0, 500, ErrorMessage = "Closed lifts must be a non-negative integer.")]
    public int? ClosedLifts { get; set; }

    public DateTime? ObservedAt { get; set; }
}