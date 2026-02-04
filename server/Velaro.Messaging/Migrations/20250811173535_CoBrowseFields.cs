using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class CoBrowseFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CobrowseRootUrl",
                table: "ConversationBases",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CobrowseSessionId",
                table: "ConversationBases",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CobrowseState",
                table: "ConversationBases",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CobrowseRootUrl",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "CobrowseSessionId",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "CobrowseState",
                table: "ConversationBases");
        }
    }
}
