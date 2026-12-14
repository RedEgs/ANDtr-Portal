namespace ANDtr.Models;

// Small helpers for showing a notice (Product) on screen.
// They're extension methods, so you can write  product.DisplayTitle()  in a view.
public static class ProductDisplay
{
    // Trade name is the most readable title, but 31 rows don't have one - fall back to the code name
    public static string DisplayTitle(this Product p)
    {
        return string.IsNullOrWhiteSpace(p.TradeName) ? p.ProductCodeName : p.TradeName;
    }

    // "02/12/2015" (DD/MM/YYYY), as on the wireframe. Blank dates show as "No date".
    public static string DateText(DateTime? date)
    {
        return date?.ToString("dd/MM/yyyy") ?? "No date";
    }

    public static string PostedDateText(this Product p)
    {
        return DateText(p.InternetPostedDate);
    }

    // "1" -> "Class I"
    public static string RecallClassText(this Product p)
    {
        return p.RecallClass switch
        {
            "1" => "Class I",
            "2" => "Class II",
            "3" => "Class III",
            _ => p.RecallClass,
        };
    }
}
