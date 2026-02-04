using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddPronunciationLexicon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PronunciationLexicons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: true),
                    TeamId = table.Column<int>(type: "int", nullable: true),
                    CorrectedText = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Misrecognitions = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PronunciationLexicons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PronunciationLexicons_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PronunciationLexicons_SiteId_Type_IsActive",
                table: "PronunciationLexicons",
                columns: new[] { "SiteId", "Type", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_PronunciationLexicons_TeamId",
                table: "PronunciationLexicons",
                column: "TeamId");

            // Seed global pronunciation rules (SiteId = NULL)
            // Type: 1 = Speech, 2 = TTS, 3 = Both
            migrationBuilder.InsertData(
                table: "PronunciationLexicons",
                columns: new[] { "SiteId", "TeamId", "CorrectedText", "Misrecognitions", "Type", "IsActive", "Order", "Notes", "CreatedAt", "CreatedBy" },
                values: new object[,]
                {
                    // Technical acronyms - TTS only
                    { null, null, "A P I", "api", 2, true, 10, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "A I", "ai", 2, true, 11, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "H T T P", "http", 2, true, 12, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "H T T P S", "https", 2, true, 13, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "J S O N", "json", 2, true, 14, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "A P I key", "api key", 2, true, 15, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "O A U T H token", "OAuth token,oauth token", 2, true, 16, "Technical term - TTS pronunciation", DateTimeOffset.UtcNow, "System" },

                    // Company/Product names - Both input and output
                    { null, null, "Eleven Labs", "elevenlabs", 2, true, 20, "Company name pronunciation", DateTimeOffset.UtcNow, "System" },
                    { null, null, "velaro", "velaro", 3, true, 21, "Company name pronunciation", DateTimeOffset.UtcNow, "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PronunciationLexicons");
        }
    }
}
