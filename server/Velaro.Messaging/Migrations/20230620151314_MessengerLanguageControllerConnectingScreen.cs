using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class MessengerLanguageControllerConnectingScreen : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConnectingAnimation",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConnectingMessage",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConnectingSubmessage",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConnectingSubtitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConnectingTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConnectingAnimation",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "ConnectingMessage",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "ConnectingSubmessage",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "ConnectingSubtitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "ConnectingTitle",
                table: "MessengerLanguageConfigs");
        }
    }
}
