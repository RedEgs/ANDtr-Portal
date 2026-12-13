namespace ANDtr.Models;

// One medical device safety/recall notice, loaded from Data/FDAdataset.xlsx by DbSeeder.
// Every text field defaults to "" (never null) - blank cells in the spreadsheet become "".
public class Product
{
    public int Id { get; set; }   // primary key - EF Core finds "Id" by name and auto-numbers it
    public string Name { get; set; } = "";                 // PRODUCT CODE, e.g. "BSZ"
    public string CodeName { get; set; } = "";             // product code name, e.g. "GAS-MACHINE, ANESTHESIA"
    public string RegNum { get; set; } = "";               // regulation number
    public string RecallNum { get; set; } = "";            // e.g. "Z-0361-2016"
    public string TradeName { get; set; } = "";            // blank for some rows
    public string RecallClass { get; set; } = "";          // "1", "2" or "3"
    public string CenterClass { get; set; } = "";          // center classification date, "MM/DD/YYYY"
    public string PostedInternetDate { get; set; } = "";   // US-style text, "MM/DD/YYYY"
    public string TerminationDate { get; set; } = "";      // "MM/DD/YYYY", blank if still open
    public string FeiNum { get; set; } = "";
    public string FirmName { get; set; } = "";
    public string RecallReason { get; set; } = "";
}
