using System.ComponentModel.DataAnnotations;

namespace SnowGoat.web.Models;

public class Resort
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3` and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Location must be between 3 and 100 characters.")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 1000 characters.")]
    public string Description { get; set; } = string.Empty;

    [Url]
    public string? ImageUrl { get; set; }
        
    [Url]
    public string? WebsiteUrl { get; set; }
}
