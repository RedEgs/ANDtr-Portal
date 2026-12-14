namespace ANDtr.Models;

// A risk review: an employee's collection of notices relevant to one piece of risk analysis
// (e.g. "Infusion pumps - Q1 supplier review"). This is what gets shared with customers.
public class RiskReview
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    // The employee who created it (AppUser ids are strings in ASP.NET Identity)
    public string CreatedById { get; set; } = "";
    public AppUser? CreatedBy { get; set; }

    public List<ReviewNotice> Notices { get; set; } = new();
    public List<ReviewShare> Shares { get; set; } = new();
}
