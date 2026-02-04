using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddAgentExternalIdToCall : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExternalId",
                table: "ConversationBases",
                newName: "ContactExternalId");

            migrationBuilder.AddColumn<string>(
                name: "AgentExternalId",
                table: "ConversationBases",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgentExternalId",
                table: "ConversationBases");

            migrationBuilder.RenameColumn(
                name: "ContactExternalId",
                table: "ConversationBases",
                newName: "ExternalId");
        }
    }
}
