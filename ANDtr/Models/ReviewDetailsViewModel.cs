namespace ANDtr.Models;

// Everything the review page (Views/Review/Details.cshtml) needs to draw itself
public class ReviewDetailsViewModel
{
    public RiskReview Review { get; set; } = null!;

    // Ids of comment authors who are customers, so their comments can be labelled "Customer"
    public HashSet<string> CustomerIds { get; set; } = new();

    // Customers who can see this review, and the ones it could still be shared with
    public List<AppUser> SharedWith { get; set; } = new();
    public List<AppUser> OtherCustomers { get; set; } = new();

    // The logged-in employee - only their own comments get a Delete button
    public string CurrentUserId { get; set; } = "";
}
