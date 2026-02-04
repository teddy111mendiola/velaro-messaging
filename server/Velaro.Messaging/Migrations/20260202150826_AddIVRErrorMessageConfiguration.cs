using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddIVRErrorMessageConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IVRErrorMessageConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: true),
                    ErrorCategory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CallerMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternativeContact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfferCallback = table.Column<bool>(type: "bit", nullable: false),
                    OfferVoicemail = table.Column<bool>(type: "bit", nullable: false),
                    MaxRetryAttempts = table.Column<int>(type: "int", nullable: true),
                    RetryMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SendAdminAlert = table.Column<bool>(type: "bit", nullable: false),
                    DisconnectAfterMessage = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IVRErrorMessageConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IVRErrorMessageConfigurations_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IVRErrorMessageConfigurations_TeamId",
                table: "IVRErrorMessageConfigurations",
                column: "TeamId");

            // Insert default error messages (SiteId = 0 for global defaults)
            migrationBuilder.Sql(@"
                INSERT INTO IVRErrorMessageConfigurations (SiteId, TeamId, ErrorCategory, CallerMessage, OfferCallback, OfferVoicemail, SendAdminAlert, DisconnectAfterMessage, IsActive, CreatedAt)
                VALUES
                (0, NULL, 'NO_WORKFLOW', 'This service is temporarily unavailable. Please contact support.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'NO_AGENTS_AVAILABLE', 'All agents are currently assisting other customers. Please try again later or leave a message.', 0, 0, 0, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'SYSTEM_ERROR', 'We''re experiencing technical difficulties. Please call back shortly.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'INPUT_TIMEOUT', 'We didn''t receive a response. Let me try that again.', 0, 0, 0, 0, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'INVALID_INPUT', 'I didn''t understand that. Let me try again.', 0, 0, 0, 0, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'WORKFLOW_ERROR', 'We encountered an issue processing your request. Please try again later.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'AI_ERROR', 'Our automated assistant is temporarily unavailable. Please call back shortly.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'TRANSCRIPTION_ERROR', 'We''re having trouble understanding. Please call back or try again later.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'TTS_ERROR', 'We''re experiencing audio difficulties. Please call back shortly.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'CONNECTION_ERROR', 'We''re experiencing connection issues. Please try your call again.', 0, 0, 1, 1, 1, SYSDATETIMEOFFSET()),
                (0, NULL, 'MAX_RETRIES_EXCEEDED', 'We''re having trouble understanding. Please call back or press 0 for assistance.', 0, 0, 0, 1, 1, SYSDATETIMEOFFSET());
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IVRErrorMessageConfigurations");
        }
    }
}
