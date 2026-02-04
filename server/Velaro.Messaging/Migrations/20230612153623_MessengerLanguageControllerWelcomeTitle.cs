using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class MessengerLanguageControllerWelcomeTitle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WelcomeSubtitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WelcomeTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WelcomeSubtitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WelcomeTitle",
                table: "MessengerLanguageConfigs");
        }
    }
}
