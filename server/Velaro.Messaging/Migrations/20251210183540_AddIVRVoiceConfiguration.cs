using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddIVRVoiceConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IVRVoiceConfigurationId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IVRVoiceConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    VoiceProvider = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    VoiceId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Speed = table.Column<double>(type: "float", nullable: false),
                    Stability = table.Column<double>(type: "float", nullable: false),
                    Similarity = table.Column<double>(type: "float", nullable: false),
                    TranscriptionProvider = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    TranscriptionLanguage = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    SpeechModel = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    VocabularyHints = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    InterruptSensitivity = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    Interruptible = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    ReportInputDuringAgentSpeech = table.Column<bool>(type: "bit", nullable: true),
                    DtmfDetection = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IVRVoiceConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IVRVoiceConfigurations_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TwilioIntegrations_IVRVoiceConfigurationId",
                table: "TwilioIntegrations",
                column: "IVRVoiceConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_IVRVoiceConfigurations_TeamId",
                table: "IVRVoiceConfigurations",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_IVRVoiceConfigurations_IVRVoiceConfigurationId",
                table: "TwilioIntegrations",
                column: "IVRVoiceConfigurationId",
                principalTable: "IVRVoiceConfigurations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_IVRVoiceConfigurations_IVRVoiceConfigurationId",
                table: "TwilioIntegrations");

            migrationBuilder.DropTable(
                name: "IVRVoiceConfigurations");

            migrationBuilder.DropIndex(
                name: "IX_TwilioIntegrations_IVRVoiceConfigurationId",
                table: "TwilioIntegrations");

            migrationBuilder.DropColumn(
                name: "IVRVoiceConfigurationId",
                table: "TwilioIntegrations");
        }
    }
}
