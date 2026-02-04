using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class MessengerLanguageControllerStartTitle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StartSubtitle1",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartSubtitle2",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartSubtitle1",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "StartSubtitle2",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "StartTitle",
                table: "MessengerLanguageConfigs");
        }
    }
}
