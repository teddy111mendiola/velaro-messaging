using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class Calendly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CalendlyEnabled",
                table: "MessengerLanguageConfigs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CalendlySubTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CalendlyTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CalendlyUrl",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CalendlyEnabled",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "CalendlySubTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "CalendlyTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "CalendlyUrl",
                table: "MessengerLanguageConfigs");
        }
    }
}
