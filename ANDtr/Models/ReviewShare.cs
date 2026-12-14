namespace ANDtr.Models;

// Gives one customer access to one review (a review can be shared with many customers).
public class ReviewShare
{
    public int Id { get; set; }
    public DateTime SharedAt { get; set; }

    public int RiskReviewId { get; set; }
    public RiskReview? RiskReview { get; set; }

    public string CustomerId { get; set; } = "";
    public AppUser? Customer { get; set; }
}
