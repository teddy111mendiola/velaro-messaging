using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddToStyleAndLangConfigs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BodyTextColor",
                table: "MessengerStyleConfigs",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeaderTextColor",
                table: "MessengerStyleConfigs",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QueueGraphicUrl",
                table: "MessengerStyleConfigs",
                type: "nvarchar(75)",
                maxLength: 75,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowLogo",
                table: "MessengerStyleConfigs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "UseContrastedColorBody",
                table: "MessengerStyleConfigs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "UseContrastedColorHeader",
                table: "MessengerStyleConfigs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OfflineMessage",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfflineTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
            
            migrationBuilder.Sql(@"
        UPDATE MessengerStyleConfigs
        SET UseContrastedColorBody = 1,
            UseContrastedColorHeader = 1,
            ShowLogo = 1
    ");

            migrationBuilder.Sql(@"
        UPDATE MessengerLanguageConfigs
        SET OfflineTitle = 'Sorry, we are offline now'
    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyTextColor",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "HeaderTextColor",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "QueueGraphicUrl",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "ShowLogo",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "UseContrastedColorBody",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "UseContrastedColorHeader",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "OfflineMessage",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "OfflineTitle",
                table: "MessengerLanguageConfigs");
        }
    }
}
