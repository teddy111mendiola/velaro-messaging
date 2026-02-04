using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddGeoLocationFieldsToConversations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CountryName",
                table: "ConversationBases",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "ConversationBases",
                type: "nvarchar(45)",
                maxLength: 45,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "ConversationBases",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "ConversationBases",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryName",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "ConversationBases");
        }
    }
}
