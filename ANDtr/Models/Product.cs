namespace ANDtr.Models;

// One medical device safety/recall notice, loaded from Data/FDAdataset.xlsx by DbSeeder.
// Every text field defaults to "" (never null) - blank cells in the spreadsheet become "".
// Dates are real DateTimes (null when the cell is blank) so the database can sort by them.
public class Product
{
    public int Id { get; set; }   // primary key - EF Core finds "Id" by name and auto-numbers it
    public string ProductCode { get; set; } = "";               // e.g. "BSZ"
    public string ProductCodeName { get; set; } = "";           // e.g. "GAS-MACHINE, ANESTHESIA"
    public string RegulationNumber { get; set; } = "";
    public string RecallNumber { get; set; } = "";              // e.g. "Z-0361-2016"
    public string ProductDescription { get; set; } = "";        // models/sizes affected - can be long
    public string TradeName { get; set; } = "";                 // blank for some rows
    public string RecallClass { get; set; } = "";               // "1", "2" or "3"
    public DateTime? ClassificationDate { get; set; }
    public DateTime? InternetPostedDate { get; set; }           // blank for 127 rows
    public DateTime? TerminationDate { get; set; }              // blank if the recall is still open
    public string FeiNumber { get; set; } = "";
    public string FirmName { get; set; } = "";
    public string ManufacturerRecallReason { get; set; } = "";
}
