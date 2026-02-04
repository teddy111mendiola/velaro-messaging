using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddSpeechTimeoutSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "EndOfSpeechTimeout",
                table: "IVRVoiceConfigurations",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxSpeechTime",
                table: "IVRVoiceConfigurations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SilenceDuration",
                table: "IVRVoiceConfigurations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SpeechTimeout",
                table: "IVRVoiceConfigurations",
                type: "int",
                nullable: true);

            // Populate existing rows with default values
            migrationBuilder.Sql("UPDATE IVRVoiceConfigurations SET SpeechTimeout = 15 WHERE SpeechTimeout IS NULL");
            migrationBuilder.Sql("UPDATE IVRVoiceConfigurations SET SilenceDuration = 2000 WHERE SilenceDuration IS NULL");
            migrationBuilder.Sql("UPDATE IVRVoiceConfigurations SET MaxSpeechTime = 180 WHERE MaxSpeechTime IS NULL");
            migrationBuilder.Sql("UPDATE IVRVoiceConfigurations SET EndOfSpeechTimeout = 3.0 WHERE EndOfSpeechTimeout IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndOfSpeechTimeout",
                table: "IVRVoiceConfigurations");

            migrationBuilder.DropColumn(
                name: "MaxSpeechTime",
                table: "IVRVoiceConfigurations");

            migrationBuilder.DropColumn(
                name: "SilenceDuration",
                table: "IVRVoiceConfigurations");

            migrationBuilder.DropColumn(
                name: "SpeechTimeout",
                table: "IVRVoiceConfigurations");
        }
    }
}
