namespace ANDtr.Models;

// Everything the employee search page needs to draw itself
public class EmployeeSearchViewModel
{
    // What the user searched/filtered by (null = not used)
    public string? Query { get; set; }
    public string? RecallClass { get; set; }    // "1", "2", "3"
    public string? ProductCode { get; set; }    // e.g. "BSZ"

    // The results for the current page
    public List<Product> Results { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }

    // The notice shown in the right-hand panel (null = nothing clicked yet)
    public Product? Selected { get; set; }

    // The employee's reviews, for the "Add to review" box in the right-hand panel
    public List<ReviewOption> MyReviews { get; set; } = new();

    // All product codes, for the suggestions under the Product Code box
    public List<string> ProductCodes { get; set; } = new();

    public bool HasFilters =>
        !string.IsNullOrEmpty(Query) || !string.IsNullOrEmpty(RecallClass) || !string.IsNullOrEmpty(ProductCode);

    // Builds the ?q=...&recallClass=...&page=...&selected=... part of a link,
    // keeping the current search so clicking a notice or a page number doesn't lose it.
    public Dictionary<string, string> Route(int? page = null, int? selected = null)
    {
        var values = new Dictionary<string, string>();
        if (!string.IsNullOrEmpty(Query)) values["q"] = Query;
        if (!string.IsNullOrEmpty(RecallClass)) values["recallClass"] = RecallClass;
        if (!string.IsNullOrEmpty(ProductCode)) values["productCode"] = ProductCode;

        var p = page ?? Page;
        if (p > 1) values["page"] = p.ToString();

        var s = selected ?? Selected?.Id;
        if (s != null) values["selected"] = s.Value.ToString();

        return values;
    }
}

// One of the employee's reviews, and whether the selected notice is already in it
public record ReviewOption(int Id, string Title, bool ContainsSelected);
