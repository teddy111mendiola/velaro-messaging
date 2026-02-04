using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class WhatsAppIntegration_embeddedsignup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthToken",
                table: "WhatsAppIntegrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessId",
                table: "WhatsAppIntegrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneId",
                table: "WhatsAppIntegrations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthToken",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropColumn(
                name: "PhoneId",
                table: "WhatsAppIntegrations");
        }
    }
}
