using System.ComponentModel.DataAnnotations;

namespace ANDtr.Models;

// What the New review / Edit review form posts back
public class ReviewForm
{
    [Required(ErrorMessage = "Give the review a title.")]
    [StringLength(120, ErrorMessage = "Keep the title under 120 characters.")]
    public string Title { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Keep the description under 1000 characters.")]
    public string? Description { get; set; }
}
