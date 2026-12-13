using System.Globalization;

namespace ANDtr.Models;

// Small helpers for showing a notice (Product) on screen.
// They're extension methods, so you can write  product.DisplayTitle()  in a view.
public static class ProductDisplay
{
    // Trade name is the most readable title, but 31 rows don't have one - fall back to the code name
    public static string DisplayTitle(this Product p)
    {
        return string.IsNullOrWhiteSpace(p.TradeName) ? p.CodeName : p.TradeName;
    }

    // The spreadsheet stores dates as US-style text: "12/02/2015" = 2 December 2015
    public static DateTime? PostedDate(this Product p)
    {
        return DateTime.TryParseExact(p.PostedInternetDate, "MM/dd/yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date) ? date : null;
    }

    // "02/12/2015" (DD/MM/YYYY), as on the wireframe
    public static string PostedDateText(this Product p)
    {
        return p.PostedDate()?.ToString("dd/MM/yyyy") ?? p.PostedInternetDate;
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
