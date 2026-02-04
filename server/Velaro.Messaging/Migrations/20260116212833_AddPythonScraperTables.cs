using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddPythonScraperTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScraperJobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Progress = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    PagesScraped = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TotalUrls = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OutputFile = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Config = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckpointData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckpointAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CanResume = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScraperJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScrapedPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ScraperJobId = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    Success = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    CharCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    WordCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ScrapedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ContentHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Structure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFaq = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FaqPairs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsProduct = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ProductInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SensitivityFlags = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtractedNumbers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LanguageCode = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    Region = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    ContentCleaned = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CleaningStats = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScrapedPages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScrapedPages_ScraperJobs_ScraperJobId",
                        column: x => x.ScraperJobId,
                        principalTable: "ScraperJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScraperErrors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    ScraperJobId = table.Column<int>(type: "int", nullable: false),
                    ErrorCategory = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    HttpStatusCode = table.Column<int>(type: "int", nullable: true),
                    ErrorDetails = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScraperErrors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScraperErrors_ScraperJobs_ScraperJobId",
                        column: x => x.ScraperJobId,
                        principalTable: "ScraperJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScrapedPages_ContentHash",
                table: "ScrapedPages",
                column: "ContentHash");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapedPages_ScraperJobId_Success",
                table: "ScrapedPages",
                columns: new[] { "ScraperJobId", "Success" });

            migrationBuilder.CreateIndex(
                name: "IX_ScrapedPages_SiteId",
                table: "ScrapedPages",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapedPages_SiteId_ScraperJobId",
                table: "ScrapedPages",
                columns: new[] { "SiteId", "ScraperJobId" });

            migrationBuilder.CreateIndex(
                name: "IX_ScraperErrors_ScraperJobId_ErrorCategory",
                table: "ScraperErrors",
                columns: new[] { "ScraperJobId", "ErrorCategory" });

            migrationBuilder.CreateIndex(
                name: "IX_ScraperErrors_SiteId",
                table: "ScraperErrors",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_ScraperErrors_SiteId_ScraperJobId",
                table: "ScraperErrors",
                columns: new[] { "SiteId", "ScraperJobId" });

            migrationBuilder.CreateIndex(
                name: "IX_ScraperJobs_JobId",
                table: "ScraperJobs",
                column: "JobId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScraperJobs_SiteId",
                table: "ScraperJobs",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_ScraperJobs_SiteId_Status",
                table: "ScraperJobs",
                columns: new[] { "SiteId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScrapedPages");

            migrationBuilder.DropTable(
                name: "ScraperErrors");

            migrationBuilder.DropTable(
                name: "ScraperJobs");
        }
    }
}
