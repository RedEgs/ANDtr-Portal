using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ANDtr.Migrations
{
    /// <inheritdoc />
    public partial class RenameNoticeFields : Migration
    {
        // The notices table is only ever a copy of Data/FDAdataset.xlsx, so instead of renaming
        // columns one by one (the generated version paired several up wrongly, e.g. RecallReason -> RecallNumber)
        // the table is dropped and rebuilt. DbSeeder refills it from the spreadsheet on the next start,
        // this time with the dates stored as real dates.

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductCode = table.Column<string>(type: "TEXT", nullable: false),
                    ProductCodeName = table.Column<string>(type: "TEXT", nullable: false),
                    RegulationNumber = table.Column<string>(type: "TEXT", nullable: false),
                    RecallNumber = table.Column<string>(type: "TEXT", nullable: false),
                    ProductDescription = table.Column<string>(type: "TEXT", nullable: false),
                    TradeName = table.Column<string>(type: "TEXT", nullable: false),
                    RecallClass = table.Column<string>(type: "TEXT", nullable: false),
                    ClassificationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    InternetPostedDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TerminationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FeiNumber = table.Column<string>(type: "TEXT", nullable: false),
                    FirmName = table.Column<string>(type: "TEXT", nullable: false),
                    ManufacturerRecallReason = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Back to the old layout (dates as text); DbSeeder from that version would refill it
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CodeName = table.Column<string>(type: "TEXT", nullable: false),
                    RegNum = table.Column<string>(type: "TEXT", nullable: false),
                    RecallNum = table.Column<string>(type: "TEXT", nullable: false),
                    TradeName = table.Column<string>(type: "TEXT", nullable: false),
                    RecallClass = table.Column<string>(type: "TEXT", nullable: false),
                    CenterClass = table.Column<string>(type: "TEXT", nullable: false),
                    PostedInternetDate = table.Column<string>(type: "TEXT", nullable: false),
                    TerminationDate = table.Column<string>(type: "TEXT", nullable: false),
                    FeiNum = table.Column<string>(type: "TEXT", nullable: false),
                    FirmName = table.Column<string>(type: "TEXT", nullable: false),
                    RecallReason = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });
        }
    }
}
