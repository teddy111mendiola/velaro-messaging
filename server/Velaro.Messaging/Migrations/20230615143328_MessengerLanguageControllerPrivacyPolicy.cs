using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class MessengerLanguageControllerPrivacyPolicy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.AddColumn<string>(
                name: "PrivacyTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrivacyUrl",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropColumn(
                name: "PrivacyTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "PrivacyUrl",
                table: "MessengerLanguageConfigs");

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
