using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddDisplayNameToWorkspaceUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkspaceUsers_SiteId_UserName",
                table: "WorkspaceUsers");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "WorkspaceUsers");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "WorkspaceUsers",
                newName: "DisplayName");

            migrationBuilder.AddColumn<int>(
                name: "FirstName",
                table: "WorkspaceUsers",
                type: "int",
                maxLength: 255,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LastName",
                table: "WorkspaceUsers",
                type: "int",
                maxLength: 255,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceUsers_SiteId_Email",
                table: "WorkspaceUsers",
                columns: new[] { "SiteId", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkspaceUsers_SiteId_Email",
                table: "WorkspaceUsers");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "WorkspaceUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "WorkspaceUsers");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "WorkspaceUsers",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "WorkspaceUsers",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceUsers_SiteId_UserName",
                table: "WorkspaceUsers",
                columns: new[] { "SiteId", "UserName" },
                unique: true);
        }
    }
}
