using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddSoundSettingsToWorkspaceUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NewConversationSound",
                table: "WorkspaceUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewMessageSound",
                table: "WorkspaceUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SoundEnabled",
                table: "WorkspaceUsers",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewConversationSound",
                table: "WorkspaceUsers");

            migrationBuilder.DropColumn(
                name: "NewMessageSound",
                table: "WorkspaceUsers");

            migrationBuilder.DropColumn(
                name: "SoundEnabled",
                table: "WorkspaceUsers");
        }
    }
}
