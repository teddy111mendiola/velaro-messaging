using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddClickToCallToLangConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClickToCallButton",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClickToCallMessage",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClickToCallTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
            
            migrationBuilder.Sql(@"
            UPDATE MessengerLanguageConfigs 
            SET ClickToCallTitle = 'Start a call',
                ClickToCallButton = 'Start call'
            WHERE ClickToCallTitle IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClickToCallButton",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "ClickToCallMessage",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "ClickToCallTitle",
                table: "MessengerLanguageConfigs");
        }
    }
}
