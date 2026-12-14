namespace ANDtr.Models;

// Links one notice to one review (a review has many notices, a notice can be in many reviews).
// Comments hang off this, so a comment is about a notice *within* a particular review.
public class ReviewNotice
{
    public int Id { get; set; }
    public DateTime AddedAt { get; set; }

    public int RiskReviewId { get; set; }
    public RiskReview? RiskReview { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public List<Comment> Comments { get; set; } = new();
}
