using System.Globalization;
using System.Text.RegularExpressions;
using ANDtr.Models;
using ClosedXML.Excel;

namespace ANDtr.Data;

public static class DbSeeder
{
    // Fills the Products table from the spreadsheet - but only if the table is empty,
    // so it runs once and doesn't add duplicates every time the app starts.
    public static void Seed(DatabaseContext db, string xlsxPath)
    {
        if (db.Products.Any())
        {
            return;
        }

        using var workbook = new XLWorkbook(xlsxPath);
        var sheet = workbook.Worksheet(1);

        foreach (var row in sheet.RowsUsed().Skip(1))   // Skip(1) = skip the header row
        {
            db.Products.Add(new Product
            {
                ProductCode = Clean(row.Cell("A")),                // PRODUCT CODE
                ProductCodeName = Clean(row.Cell("B")),            // Product Code Name
                RegulationNumber = Clean(row.Cell("C")),           // Regulation Number
                RecallNumber = Clean(row.Cell("D")),               // RECALL_NUMBER
                ProductDescription = Clean(row.Cell("E")),         // PRODUCT_DESCRIPTION
                TradeName = Clean(row.Cell("F")),                  // TRADE_NAME (blank for some rows)
                RecallClass = Clean(row.Cell("G")),                // RECALL_CLASS
                ClassificationDate = ReadDate(row.Cell("H")),      // CENTER_CLASSIFICATION_DT
                InternetPostedDate = ReadDate(row.Cell("I")),      // POSTED_INTERNET_DT
                TerminationDate = ReadDate(row.Cell("J")),         // TERMINATION_DT
                FeiNumber = Clean(row.Cell("K")),                  // FEI_NUMBER
                FirmName = Clean(row.Cell("L")),                   // FIRM_NAME
                ManufacturerRecallReason = Clean(row.Cell("M")),   // MANUFACTURER_RECALL_REASON
            });
        }

        db.SaveChanges();   // one INSERT per row, all sent together
    }

    // Some cells have trailing spaces or line breaks - squash them into single spaces
    private static string Clean(IXLCell cell)
    {
        return Regex.Replace(cell.GetString(), @"\s+", " ").Trim();
    }

    // Most date cells are US-style text ("11/17/2016"), but a few are real Excel dates - handle both.
    // Blank or unreadable cells become null rather than stopping the import.
    private static DateTime? ReadDate(IXLCell cell)
    {
        if (cell.DataType == XLDataType.DateTime)
        {
            return cell.GetDateTime().Date;
        }

        return DateTime.TryParseExact(Clean(cell), "MM/dd/yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date) ? date : null;
    }
}
